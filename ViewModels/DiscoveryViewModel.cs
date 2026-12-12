using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Dating.Models;
using Dating.Services;
using System.Collections.ObjectModel;
namespace Dating.ViewModels
{
    public partial class DiscoveryViewModel : BaseViewModel
    {
        private readonly DatingService _service;
        private readonly SessionService _sessions;
        private readonly HashSet<Guid> _passed = new();
        private Guid _viewerId;
        private DiscoveryProfileResponse? _lastPassed;
        [ObservableProperty] private bool canUndoPass;
        private int _page;
        private bool _hasMore = true;
        public ObservableCollection<DiscoveryProfileResponse> Profiles { get; } = new();
        public DiscoveryViewModel(DatingService service, SessionService sessions) { _service = service; _sessions = sessions; }
        [RelayCommand] public Task RefreshAsync() => RunAsync(async () =>
        {
            Guid viewerId = (await _sessions.GetAsync())?.AccountId ?? throw new UnauthorizedAccessException("Please log in again.");
            if (_viewerId != viewerId) { _passed.Clear(); _lastPassed = null; CanUndoPass = false; _viewerId = viewerId; }
            Profiles.Clear(); _page = 0; _hasMore = true;
            await FillEmptyListAsync();
        });
        private async Task LoadNextPageAsync()
        {
            var page = await _service.DiscoverAsync(_page + 1);
            var profiles = page.Where(p => !_passed.Contains(p.AccountId) && !Profiles.Any(existing => existing.AccountId == p.AccountId)).ToList();
            var photos = await _service.GetPhotosAsync(profiles.Select(p => p.AccountId));
            foreach (var profile in profiles) { profile.PhotoSource = photos[profile.AccountId]; Profiles.Add(profile); }
            _page++; _hasMore = page.Count == 20;
        }
        private async Task FillEmptyListAsync()
        {
            do { if (!_hasMore) return; await LoadNextPageAsync(); } while (Profiles.Count == 0 && _hasMore);
        }
        [RelayCommand] private Task LoadMoreAsync() => _hasMore ? RunAsync(FillEmptyListAsync) : Task.CompletedTask;
        [RelayCommand] private Task PassAsync(DiscoveryProfileResponse profile) => RunAsync(async () =>
        {
            if (!Profiles.Contains(profile)) return;
            _lastPassed = profile; CanUndoPass = true;
            _passed.Add(profile.AccountId);
            Profiles.Remove(profile);
            StatusMessage = $"Passed on {profile.FirstName}. This skips the profile for this browsing session.";
            if (Profiles.Count == 0 && _hasMore) await FillEmptyListAsync();
        });
        [RelayCommand] private Task UndoPassAsync() => RunAsync(() =>
        {
            if (_lastPassed is null) return Task.CompletedTask;
            var restored = _lastPassed;
            _passed.Remove(restored.AccountId);
            if (!Profiles.Any(p => p.AccountId == restored.AccountId)) Profiles.Insert(0, restored);
            _lastPassed = null; CanUndoPass = false;
            StatusMessage = $"Restored {restored.FirstName}. No likes were changed.";
            return Task.CompletedTask;
        });
        [RelayCommand] private Task ViewProfileAsync(DiscoveryProfileResponse profile) => Shell.Current.GoToAsync(nameof(MemberProfilePage), new Dictionary<string, object> { ["AccountId"] = profile.AccountId });
        [RelayCommand] private Task LikeAsync(DiscoveryProfileResponse profile) => RunAsync(async () =>
        {
            if (!Profiles.Contains(profile)) return;
            var result = await _service.LikeAsync(profile.AccountId);
            Profiles.Remove(profile); _page = 0; _hasMore = true;
            StatusMessage = result.IsMatch ? $"You matched with {profile.FirstName}! Open Matches to start chatting." : $"Liked {profile.FirstName}.";
            if (result.IsMatch && result.MatchId is Guid matchId)
            {
                bool message = await Shell.Current.DisplayAlertAsync("You matched!", $"You and {profile.FirstName} liked each other.", "Message", "Keep browsing");
                if (message)
                {
                    var conversation = await _service.OpenConversationAsync(matchId);
                    await Shell.Current.GoToAsync(nameof(ChatPage), new Dictionary<string, object>
                    {
                        ["ConversationId"] = conversation.ConversationId,
                        ["OtherName"] = profile.FirstName,
                        ["CanSend"] = true
                    });
                    return;
                }
            }
            if (Profiles.Count == 0) await FillEmptyListAsync();
        });
        [RelayCommand] private Task BlockAsync(DiscoveryProfileResponse profile) => RunAsync(async () =>
        {
            if (!await Shell.Current.DisplayAlertAsync("Block profile?", $"Block {profile.FirstName}?", "Block", "Cancel")) return;
            await _service.BlockAsync(profile.AccountId);
            Profiles.Remove(profile); _page = 0; _hasMore = true;
            StatusMessage = "Profile blocked.";
            if (Profiles.Count == 0) await FillEmptyListAsync();
        });
    }
}
