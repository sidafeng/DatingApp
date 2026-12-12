using Dating.Services;
using Microsoft.Extensions.DependencyInjection;
namespace Dating
{
    public partial class AppShell : Shell
    {
        private readonly SessionService _sessionService;
        private readonly UnreadMessageService _unread;
        private readonly MatchNotificationService _matchNotifications;
        private readonly IDispatcherTimer _unreadTimer;
        public bool IsForeground { get; private set; } = true;
        public AppShell(IServiceProvider services, SessionService sessionService, UnreadMessageService unread, MatchNotificationService matchNotifications)
        {
            InitializeComponent();
            _sessionService = sessionService;
            _unread = unread;
            _matchNotifications = matchNotifications;
            _unreadTimer = Dispatcher.CreateTimer();
            _unreadTimer.Interval = TimeSpan.FromSeconds(5);
            _unreadTimer.Tick += async (_, _) => await RefreshUnreadAsync();
            LoginContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<LoginPage>());
            MainContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<DiscoveryPage>());
            MatchesContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<MatchesPage>());
            MessagesContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<ConversationsPage>());
            AccountContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<AccountPage>());
            AdminContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<AdminConsolePage>());
            Navigated += OnNavigated;
            Routing.RegisterRoute(nameof(AdminAccountPage), typeof(AdminAccountPage));
            Routing.RegisterRoute(nameof(AdminAuditPage), typeof(AdminAuditPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(DiscoveryPage), typeof(DiscoveryPage));
            Routing.RegisterRoute(nameof(MatchesPage), typeof(MatchesPage));
            Routing.RegisterRoute(nameof(ActivityPage), typeof(ActivityPage));
            Routing.RegisterRoute(nameof(ConversationsPage), typeof(ConversationsPage));
            Routing.RegisterRoute(nameof(ChatPage), typeof(ChatPage));
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
            Routing.RegisterRoute(nameof(HelpPage), typeof(HelpPage));
            Routing.RegisterRoute(nameof(MemberProfilePage), typeof(MemberProfilePage));
            Routing.RegisterRoute(nameof(BlockedAccountsPage), typeof(BlockedAccountsPage));
        }
        public void SetForeground(bool foreground)
        {
            IsForeground = foreground;
            if (foreground) { _unreadTimer.Start(); _ = RefreshUnreadAsync(); }
            else _unreadTimer.Stop();
        }
        private Task RefreshUnreadAsync() => IsForeground && CurrentPage is not LoginPage && CurrentPage is not RegisterPage
            ? Task.WhenAll(_unread.RefreshAsync(), _matchNotifications.RefreshAsync()) : Task.CompletedTask;
        private async void OnNavigated(object? sender, ShellNavigatedEventArgs args)
        {
            bool admin = false;
            try { admin = (await _sessionService.GetAsync())?.IsAdmin == true; } catch { }
            Shell.SetFlyoutItemIsVisible(ProfileMenu, !admin);
            Shell.SetFlyoutItemIsVisible(ActivityMenu, !admin);
            Shell.SetFlyoutItemIsVisible(AdminContent, admin);
            Shell.SetFlyoutItemIsVisible(MainContent, !admin);
            Shell.SetFlyoutItemIsVisible(MatchesContent, !admin);
            Shell.SetFlyoutItemIsVisible(MessagesContent, !admin);
            if (IsForeground) _unreadTimer.Start();
            await RefreshUnreadAsync();
        }
        private async void OnProfileClicked(object? sender, EventArgs args)
        {
            FlyoutIsPresented = false;
            await GoToAsync("//AccountRoot");
            await GoToAsync(nameof(ProfilePage));
        }
        private async void OnActivityClicked(object? sender, EventArgs args)
        {
            FlyoutIsPresented = false;
            await GoToAsync(nameof(ActivityPage));
        }
        private async void OnHelpClicked(object? sender, EventArgs args)
        {
            FlyoutIsPresented = false;
            await GoToAsync(nameof(HelpPage));
        }
        private async void OnBlockedAccountsClicked(object? sender, EventArgs args)
        {
            FlyoutIsPresented = false;
            await GoToAsync("//AccountRoot");
            await GoToAsync(nameof(BlockedAccountsPage));
        }
        private async void OnLogoutClicked(object? sender, EventArgs args)
        {
            FlyoutIsPresented = false;
            _sessionService.Clear();
            await GoToAsync("//LoginPage");
        }
    }
}