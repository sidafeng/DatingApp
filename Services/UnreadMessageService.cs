using CommunityToolkit.Mvvm.ComponentModel;

namespace Dating.Services
{
    public partial class UnreadMessageService : ObservableObject
    {
        private readonly DatingService _service;
        private readonly SessionService _sessions;
        private bool _refreshing;
        private int _revision;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasUnread))]
        [NotifyPropertyChangedFor(nameof(BadgeText))]
        private int unreadCount;
        public bool HasUnread => UnreadCount > 0;
        public string BadgeText => UnreadCount > 99 ? "99+" : UnreadCount.ToString();
        public UnreadMessageService(DatingService service, SessionService sessions)
        {
            _service = service;
            _sessions = sessions;
            sessions.SessionChanged += (_, _) => { _revision++; UnreadCount = 0; };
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
                var summary = await _service.GetUnreadCountAsync();
                if (revision == _revision) UnreadCount = summary.UnreadCount;
            }
            catch (UnauthorizedAccessException) { UnreadCount = 0; }
            catch (Exception) { /* Keep the last count during a temporary connection failure. */ }
            finally { _refreshing = false; }
        }
    }
}
