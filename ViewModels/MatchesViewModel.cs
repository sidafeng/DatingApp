using CommunityToolkit.Mvvm.Input;
using Dating.Models;
using Dating.Services;
using System.Collections.ObjectModel;

namespace Dating.ViewModels
{
    public partial class MatchesViewModel : BaseViewModel
    {
        private readonly DatingService _service;
        private readonly MatchNotificationService _notifications;
        public ObservableCollection<MatchResponse> Matches { get; } = new();
        public MatchesViewModel(DatingService service, MatchNotificationService notifications) { _service = service; _notifications = notifications; }
        [RelayCommand] public Task RefreshAsync() => RunAsync(async () =>
        {
            Matches.Clear();
            var all = new List<MatchResponse>();
            for (int page = 1; ; page++)
            {
                var batch = await _service.GetMatchesAsync(page);
                all.AddRange(batch);
                if (batch.Count < 100) break;
            }
            Matches.Clear();
            var photos = await _service.GetPhotosAsync(all.Select(m => m.OtherAccountId));
            foreach (var match in all.DistinctBy(m => m.MatchId)) { match.PhotoSource = photos[match.OtherAccountId]; Matches.Add(match); }
            if (Shell.Current is AppShell { IsForeground: true } && Shell.Current.CurrentPage is MatchesPage)
            {
                foreach (var batch in all.Where(match => match.IsNew).Chunk(100)) await _service.MarkMatchesSeenAsync(batch);
                await _notifications.RefreshAsync();
            }
        });
        [RelayCommand] private Task ActivityAsync() => Shell.Current.GoToAsync(nameof(ActivityPage));
        [RelayCommand] private Task ViewProfileAsync(MatchResponse match) => Shell.Current.GoToAsync(nameof(MemberProfilePage), new Dictionary<string, object> { ["AccountId"] = match.OtherAccountId });
        [RelayCommand] private Task ChatAsync(MatchResponse match) => RunAsync(async () =>
        {
            var conversation = await _service.OpenConversationAsync(match.MatchId);
            await Shell.Current.GoToAsync(nameof(ChatPage), new Dictionary<string, object>
            {
                ["ConversationId"] = conversation.ConversationId,
                ["OtherName"] = match.FirstName,
                ["CanSend"] = true
            });
        });
        [RelayCommand] private Task UnmatchAsync(MatchResponse match) => RunAsync(async () =>
        {
            if (!await Shell.Current.DisplayAlertAsync("Unmatch?", $"Stop matching with {match.FirstName}? Existing chat history will remain in Messages.", "Unmatch", "Cancel")) return;
            await _service.UnmatchAsync(match.MatchId);
            Matches.Remove(match);
        });
        [RelayCommand] private Task BlockAsync(MatchResponse match) => RunAsync(async () =>
        {
            if (!await Shell.Current.DisplayAlertAsync("Block?", $"Block {match.FirstName}?", "Block", "Cancel")) return;
            await _service.BlockAsync(match.OtherAccountId);
            Matches.Remove(match);
        });
    }
}
