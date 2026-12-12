namespace Dating.Controls
{
    public partial class MobileHeader : ContentView
    {
        public static readonly BindableProperty ShowBackProperty = BindableProperty.Create(nameof(ShowBack), typeof(bool), typeof(MobileHeader), false, propertyChanged: OnShowBackChanged);
        public bool ShowBack { get => (bool)GetValue(ShowBackProperty); set => SetValue(ShowBackProperty, value); }
        public static readonly BindableProperty ShowPreferencesProperty = BindableProperty.Create(nameof(ShowPreferences), typeof(bool), typeof(MobileHeader), true, propertyChanged: (bindable, oldValue, newValue) => ((MobileHeader)bindable).PreferencesButton.IsVisible = (bool)newValue);
        public bool ShowPreferences { get => (bool)GetValue(ShowPreferencesProperty); set => SetValue(ShowPreferencesProperty, value); }
        public MobileHeader() { InitializeComponent(); }
        private Dating.Services.MatchNotificationService? _matchNotifications;
        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
            _matchNotifications = Handler?.MauiContext?.Services.GetService(typeof(Dating.Services.MatchNotificationService)) as Dating.Services.MatchNotificationService;
            MatchBanner.BindingContext = _matchNotifications;
        }
        private async void OnMatchAlertTapped(object? sender, TappedEventArgs args)
        {
            await Shell.Current.GoToAsync("//MatchesRoot");
            if (Shell.Current.CurrentPage.BindingContext is Dating.ViewModels.MatchesViewModel matches)
                await matches.RefreshAsync();
        }
        private void OnDismissMatchAlert(object? sender, EventArgs args) => _matchNotifications?.DismissBanner();
        private static void OnShowBackChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var header = (MobileHeader)bindable;
            header.MenuButton.Source = (bool)newValue ? "icon_back.png" : "icon_menu.png";
            SemanticProperties.SetDescription(header.MenuButton, (bool)newValue ? "Go back" : "Open navigation menu");
        }
        private async void OnMenuClicked(object? sender, EventArgs args)
        {
            if (ShowBack) await Shell.Current.GoToAsync("..");
            else Shell.Current.FlyoutIsPresented = true;
        }
        private async void OnPreferencesClicked(object? sender, EventArgs args) => await Shell.Current.GoToAsync(nameof(ProfilePage));
    }
}
