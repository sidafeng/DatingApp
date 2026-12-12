using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dating.Models;
using Dating.Services;
using System.Collections.ObjectModel;
namespace Dating.ViewModels
{
    public partial class ActivityViewModel : BaseViewModel
    {
        private readonly DatingService _service;
        private readonly MatchNotificationService _notifications;
        private int _page;
        [ObservableProperty] private bool hasMore;
        public ObservableCollection<ActivityResponse> Entries { get; } = new();
        public ActivityViewModel(DatingService service, MatchNotificationService notifications) { _service = service; _notifications = notifications; }
        [RelayCommand] public Task RefreshAsync() => RunAsync(async () =>
        {
            Entries.Clear(); _page = 0; HasMore = false;
            await LoadNextAsync();
        });
        private async Task LoadNextAsync()
        {
            var batch = await _service.GetActivityAsync(_page + 1);
            foreach (var entry in batch)
                if (!Entries.Any(existing => existing.ActivityId == entry.ActivityId)) Entries.Add(entry);
            _page++; HasMore = batch.Count == 20;
        }
        [RelayCommand] private Task LoadMoreAsync() => HasMore ? RunAsync(LoadNextAsync) : Task.CompletedTask;
        [RelayCommand] private Task OpenAsync(ActivityResponse entry) => RunAsync(async () =>
        {
            if (!entry.CanOpen) { StatusMessage = "This profile or conversation is no longer available."; return; }
            if (entry.Kind == "SentLike")
            {
                await Shell.Current.GoToAsync(nameof(MemberProfilePage), new Dictionary<string, object> { ["AccountId"] = entry.RelatedAccountId });
                return;
            }
            Guid? conversationId = entry.ConversationId;
            if (!conversationId.HasValue && entry.MatchId is Guid matchId) conversationId = (await _service.OpenConversationAsync(matchId)).ConversationId;
            if (!conversationId.HasValue) return;
            await Shell.Current.GoToAsync(nameof(ChatPage), new Dictionary<string, object>
            {
                ["ConversationId"] = conversationId.Value, ["OtherName"] = entry.FirstName ?? "Conversation", ["CanSend"] = entry.CanSendMessages
            });
            if (entry.Kind == "Match" && entry.MatchId is Guid id && entry.NotificationId is Guid notificationId)
            {
                await _service.MarkMatchesSeenAsync(new[] { new MatchResponse { MatchId = id, NotificationId = notificationId } });
                await _notifications.RefreshAsync();
            }
        });
    }
}
