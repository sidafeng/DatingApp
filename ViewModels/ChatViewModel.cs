using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dating.Models;
using Dating.Services;
using System.Collections.ObjectModel;

namespace Dating.ViewModels
{
    public partial class ChatViewModel : BaseViewModel
    {
        private readonly DatingService _service;
        private readonly SessionService _sessionService;
        private readonly UnreadMessageService _unread;
        public bool IsVisible { get; set; }
        private Guid? _lastReadMessageId;
        private Guid _conversationId;
        private Guid _accountId;
        private Guid? _otherAccountId;
        private bool _loaded;
        private int _historyRevision;
        [ObservableProperty] private ImageSource otherPhoto = ImageSource.FromFile("dotnet_bot.png");
        [ObservableProperty] private bool hasLoaded;
        public bool ShowEmptyConversation => HasLoaded && !IsBusy && Messages.Count == 0 && string.IsNullOrWhiteSpace(ErrorMessage);
        public string ConversationState => IsReadOnly ? "Read-only · your history is saved" : "Private conversation";
        [ObservableProperty] private string otherName = "Conversation";
        [ObservableProperty] private string content = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsReadOnly))]
        [NotifyPropertyChangedFor(nameof(ConversationState))]
        private bool canSend;
        public bool IsReadOnly => !CanSend;
        public bool CanCompose => CanSend && !IsBusy;
        [ObservableProperty] private bool hasOlderMessages = true;
        public ObservableCollection<ChatMessage> Messages { get; } = new();
        public ChatViewModel(DatingService service, SessionService sessionService, UnreadMessageService unread)
        {
            _service = service;
            _unread = unread;
            _sessionService = sessionService;
            Messages.CollectionChanged += (_, _) => OnPropertyChanged(nameof(ShowEmptyConversation));
            PropertyChanged += (_, args) =>
            {
                if (args.PropertyName is nameof(IsBusy) or nameof(ErrorMessage) or nameof(HasLoaded))
                    OnPropertyChanged(nameof(ShowEmptyConversation));
                if (args.PropertyName is nameof(IsBusy) or nameof(CanSend)) OnPropertyChanged(nameof(CanCompose));
            };
        }
        public void Initialize(Guid id, string name, bool canSend)
        {
            if (_conversationId != id) _lastReadMessageId = null;
            _conversationId = id;
            OtherName = name;
            CanSend = canSend;
        }
        public Task LoadAsync() => RunAsync(async () =>
        {
            _historyRevision++;
            _accountId = (await _sessionService.GetAsync())?.AccountId ?? throw new UnauthorizedAccessException("Please log in again.");
            var conversations = await _service.GetConversationsAsync();
            var current = conversations.SingleOrDefault(c => c.ConversationId == _conversationId);
            _otherAccountId = current?.OtherAccountId;
            OtherPhoto = _otherAccountId.HasValue ? await _service.GetPhotoAsync(_otherAccountId.Value) : ImageSource.FromFile("dotnet_bot.png");
            CanSend = current?.CanSendMessages == true;
            if (current is not null) OtherName = current.OtherFirstName ?? "Deleted account";
            var batch = await _service.GetMessagesAsync(_conversationId);
            Messages.Clear();
            foreach (var message in batch) Messages.Add(ToChatMessage(message));
            HasOlderMessages = batch.Count == 50;
            _loaded = true;
            HasLoaded = true;
            OnPropertyChanged(nameof(ShowEmptyConversation));
            await MarkLoadedReadAsync(batch);
        });
        [RelayCommand] private Task LoadOlderAsync() => RunAsync(async () =>
        {
            if (!_loaded || !HasOlderMessages || Messages.Count == 0) return;
            _historyRevision++;
            var batch = await _service.GetMessagesAsync(_conversationId, Messages[0].MessageId);
            for (int index = batch.Count - 1; index >= 0; index--)
                if (!Messages.Any(m => m.MessageId == batch[index].MessageId)) Messages.Insert(0, ToChatMessage(batch[index]));
            HasOlderMessages = batch.Count == 50;
            await MarkLoadedReadAsync(batch, olderHistory: true);
        });
        [RelayCommand] private Task SendAsync() => RunAsync(async () =>
        {
            if (!CanSend) { ErrorMessage = "Sending is disabled for this conversation."; return; }
            if (Content.Length == 0) { ErrorMessage = "Enter a message."; return; }
            if (Content.Length > 5000) { ErrorMessage = "Messages can contain up to 5,000 characters."; return; }
            _historyRevision++;
            var saved = await _service.SendMessageAsync(_conversationId, Content);
            if (!Messages.Any(message => message.MessageId == saved.MessageId)) Messages.Add(ToChatMessage(saved));
            Content = string.Empty;
        });
        [RelayCommand] private Task RefreshAsync() => LoadAsync();
        private bool _polling;
        public async Task PollAsync()
        {
            if (!IsVisible || Shell.Current is not AppShell { IsForeground: true } || !_loaded || IsBusy || _polling) return;
            _polling = true;
            int revision = _historyRevision;
            try
            {
                var conversations = await _service.GetConversationsAsync();
                var current = conversations.SingleOrDefault(c => c.ConversationId == _conversationId);
                if (_otherAccountId.HasValue && current?.OtherAccountId is null)
                {
                    await LoadAsync();
                    return;
                }
                CanSend = current?.CanSendMessages == true;
                if (current is not null) OtherName = current.OtherFirstName ?? "Deleted account";
                var latest = await _service.GetMessagesAsync(_conversationId);
                if (revision != _historyRevision || IsBusy) return;
                if (Messages.Count > 0 && latest.Count == 50 && !latest.Any(m => Messages.Any(existing => existing.MessageId == m.MessageId)))
                {
                    StatusMessage = "More messages arrived. Refresh to load the latest history.";
                    return;
                }
                // A short batch contains the complete conversation, including deletions.
                if (latest.Count < 50)
                {
                    foreach (var removed in Messages.Where(m => !latest.Any(latestMessage => latestMessage.MessageId == m.MessageId)).ToList())
                        Messages.Remove(removed);
                }
                foreach (var message in latest)
                    if (!Messages.Any(existing => existing.MessageId == message.MessageId)) Messages.Add(ToChatMessage(message));
                await MarkLoadedReadAsync(latest);
            }
            catch (UnauthorizedAccessException)
            {
                CanSend = false;
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception)
            {
                StatusMessage = "Messages could not refresh. Tap Refresh to try again.";
            }
            finally { _polling = false; }
        }

        private async Task MarkLoadedReadAsync(List<MessageResponse> messages, bool olderHistory = false)
        {
            if (!IsVisible || Shell.Current is not AppShell { IsForeground: true } || messages.Count == 0) return;
            Guid lastMessageId = messages[^1].MessageId;
            if (!olderHistory && _lastReadMessageId == lastMessageId) return;
            var incomingIds = messages.Where(message => message.SenderAccountId != _accountId).Select(message => message.MessageId).ToList();
            if (incomingIds.Count > 0) await _service.MarkConversationReadAsync(_conversationId, incomingIds);
            if (!olderHistory) _lastReadMessageId = lastMessageId;
            await _unread.RefreshAsync();
        }

        private static string FormatTimestamp(DateTimeOffset timestamp)
        {
            var local = timestamp.LocalDateTime;
            string day = local.Date == DateTime.Today ? "Today" : local.Date == DateTime.Today.AddDays(-1) ? "Yesterday" : local.ToString(local.Year == DateTime.Today.Year ? "MMM d" : "MMM d, yyyy");
            return $"{day} · {local:t}";
        }
        private ChatMessage ToChatMessage(MessageResponse message) => new()
        {
            MessageId = message.MessageId,
            IsMine = message.SenderAccountId == _accountId,
            Content = message.Content,
            Caption = FormatTimestamp(message.SentAtUtc)
        };
    }
}
