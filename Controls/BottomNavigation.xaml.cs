namespace Dating.Controls
{
    public partial class BottomNavigation : ContentView
    {
        public static readonly BindableProperty SelectedTabProperty = BindableProperty.Create(nameof(SelectedTab), typeof(string), typeof(BottomNavigation), "Discover", propertyChanged: (bindable, oldValue, newValue) => ((BottomNavigation)bindable).UpdateSelection());
        public string SelectedTab { get => (string)GetValue(SelectedTabProperty); set => SetValue(SelectedTabProperty, value); }
        private bool _navigating;
        public BottomNavigation() { InitializeComponent(); UpdateSelection(); }
        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
            if (Handler?.MauiContext?.Services.GetService(typeof(Dating.Services.UnreadMessageService)) is Dating.Services.UnreadMessageService unread)
                UnreadBadge.BindingContext = unread;
            if (Handler?.MauiContext?.Services.GetService(typeof(Dating.Services.MatchNotificationService)) is Dating.Services.MatchNotificationService matches)
                MatchBadge.BindingContext = matches;
        }
        private void UpdateSelection()
        {
            if (DiscoverPill is null) return;
            var items = new[] { (DiscoverPill, DiscoverLabel, "Discover"), (MatchesPill, MatchesLabel, "Matches"), (MessagesPill, MessagesLabel, "Messages"), (AccountPill, AccountLabel, "You") };
            foreach (var (pill, label, name) in items)
            {
                pill.BackgroundColor = Color.FromArgb(SelectedTab == name ? "#292547" : "#10182D");
                label.TextColor = Color.FromArgb(SelectedTab == name ? "#C9BFFF" : "#A4AFCB");
            }
        }
        private async Task NavigateAsync(string route)
        {
            if (_navigating) return;
            _navigating = true;
            try { await Shell.Current.GoToAsync(route, false); }
            finally { _navigating = false; }
        }
        private async void OnDiscoverTapped(object? sender, TappedEventArgs args) => await NavigateAsync("//MainPage");
        private async void OnMatchesTapped(object? sender, TappedEventArgs args) => await NavigateAsync("//MatchesRoot");
        private async void OnMessagesTapped(object? sender, TappedEventArgs args) => await NavigateAsync("//MessagesRoot");
        private async void OnAccountTapped(object? sender, TappedEventArgs args) => await NavigateAsync("//AccountRoot");
    }
}
