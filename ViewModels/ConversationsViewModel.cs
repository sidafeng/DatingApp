using CommunityToolkit.Mvvm.Input;
using Dating.Models;
using Dating.Services;
using System.Collections.ObjectModel;

namespace Dating.ViewModels
{
    public partial class ConversationsViewModel : BaseViewModel
    {
        private readonly DatingService _service;
        public ObservableCollection<ConversationResponse> Conversations { get; } = new();
        public ConversationsViewModel(DatingService service) { _service = service; }
        private bool _polling;
        private readonly SemaphoreSlim _refreshGate = new(1, 1);
        [RelayCommand] public Task RefreshAsync() => RunAsync(async () =>
        {
            await SynchronizeAsync(reset: true);
        });
        public async Task PollAsync()
        {
            if (IsBusy || _polling) return;
            _polling = true;
            try { await SynchronizeAsync(); }
            catch (UnauthorizedAccessException) { await Shell.Current.GoToAsync("//LoginPage"); }
            catch (Exception) { StatusMessage = "Conversations could not refresh. Tap Refresh to try again."; }
            finally { _polling = false; }
        }
        private async Task SynchronizeAsync(bool reset = false)
        {
            await _refreshGate.WaitAsync();
            try
            {
                var conversations = await _service.GetConversationsAsync();
                if (reset) Conversations.Clear();
                foreach (var removed in Conversations.Where(c => !conversations.Any(next => next.ConversationId == c.ConversationId)).ToList())
                    Conversations.Remove(removed);
                for (int index = 0; index < conversations.Count; index++)
                {
                    var next = conversations[index];
                    var existing = Conversations.FirstOrDefault(c => c.ConversationId == next.ConversationId);
                    if (existing is not null)
                    {
                        int oldIndex = Conversations.IndexOf(existing);
                        if (oldIndex != index) Conversations.Move(oldIndex, index);
                        if (existing.UnreadCount == next.UnreadCount && existing.LastMessage?.MessageId == next.LastMessage?.MessageId
                            && existing.OtherAccountId == next.OtherAccountId && existing.OtherFirstName == next.OtherFirstName
                            && existing.CanSendMessages == next.CanSendMessages) continue;
                    }
                    next.PhotoSource = existing?.OtherAccountId == next.OtherAccountId && existing is not null
                        ? existing.PhotoSource
                        : next.OtherAccountId is Guid accountId ? await _service.GetPhotoAsync(accountId) : ImageSource.FromFile("dotnet_bot.png");
                    if (existing is null) Conversations.Insert(index, next);
                    else Conversations[index] = next;
                }
            }
            finally { _refreshGate.Release(); }
        }
        [RelayCommand] private Task OpenAsync(ConversationResponse conversation) => RunAsync(async () =>
        {
            await Shell.Current.GoToAsync(nameof(ChatPage), new Dictionary<string, object>
            {
                ["ConversationId"] = conversation.ConversationId,
                ["OtherName"] = conversation.OtherFirstName ?? "Deleted account",
                ["CanSend"] = conversation.CanSendMessages
            });
        });
    }
}
