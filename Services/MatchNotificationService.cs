using CommunityToolkit.Mvvm.ComponentModel;
namespace Dating.Services
{
    public partial class MatchNotificationService : ObservableObject
    {
        private readonly DatingService _service;
        private readonly SessionService _sessions;
        private bool _refreshing;
        private int _revision;
        private Guid? _dismissedNotification;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasUnread))]
        [NotifyPropertyChangedFor(nameof(BadgeText))]
        [NotifyPropertyChangedFor(nameof(HasBanner))]
        [NotifyPropertyChangedFor(nameof(BannerText))]
        private int unreadCount;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasBanner))]
        private Guid? latestNotificationId;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(BannerText))]
        private string? latestFirstName;
        public bool HasUnread => UnreadCount > 0;
        public string BadgeText => UnreadCount > 99 ? "99+" : UnreadCount.ToString();
        public bool HasBanner => HasUnread && LatestNotificationId.HasValue && LatestNotificationId != _dismissedNotification;
        public string BannerText => UnreadCount > 1 ? $"{UnreadCount} new matches · View matches" : $"New match with {LatestFirstName} · View matches";
        public MatchNotificationService(DatingService service, SessionService sessions)
        {
            _service = service;
            _sessions = sessions;
            sessions.SessionChanged += (_, _) =>
            {
                _revision++;
                UnreadCount = 0;
                LatestNotificationId = null;
                LatestFirstName = null;
                _dismissedNotification = null;
            };
        }
        public void DismissBanner()
        {
            _dismissedNotification = LatestNotificationId;
            OnPropertyChanged(nameof(HasBanner));
        }
        public async Task RefreshAsync()
        {
            if (_refreshing) return;
            _refreshing = true;
            int revision = _revision;
            try
            {
                var session = await _sessions.GetAsync();
                if (session is null || session.IsAdmin) { UnreadCount = 0; return; }
                var result = await _service.GetMatchNotificationsAsync();
                if (revision != _revision) return;
                LatestFirstName = result.LatestFirstName;
                LatestNotificationId = result.LatestNotificationId;
                UnreadCount = result.UnreadCount;
            }
            catch (UnauthorizedAccessException) { UnreadCount = 0; }
            catch (Exception) { /* Keep the last badge during a temporary connection failure. */ }
            finally { _refreshing = false; }
        }
    }
}
