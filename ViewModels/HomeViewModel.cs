using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Dating.Services;

namespace Dating.ViewModels
{
    public partial class HomeViewModel : BaseViewModel
    {
        [ObservableProperty] private string signedInAs = "Signed in";
        [ObservableProperty] [NotifyPropertyChangedFor(nameof(IsRegularUser))] private bool isAdmin;
        public bool IsRegularUser => !IsAdmin;
        private readonly SessionService _sessionService;
        private readonly DatingService _datingService;
        public HomeViewModel(SessionService sessionService, DatingService datingService)
        {
            _sessionService = sessionService;
            _datingService = datingService;
        }
        public Task LoadAsync() => RunAsync(async () =>
        {
            var session = await _sessionService.GetAsync();
            if (session is null) { await Shell.Current.GoToAsync("//LoginPage"); return; }
            IsAdmin = session.IsAdmin;
            SignedInAs = string.IsNullOrWhiteSpace(session.Email) ? "Signed in" : $"Signed in as {session.Email}";
        });
        [RelayCommand] private Task AdminConsoleAsync() => Shell.Current.GoToAsync("//AdminRoot");
        [RelayCommand] private Task DiscoverAsync() => Shell.Current.GoToAsync("//MainPage");
        [RelayCommand] private Task MatchesAsync() => Shell.Current.GoToAsync("//MatchesRoot");
        [RelayCommand] private Task ConversationsAsync() => Shell.Current.GoToAsync("//MessagesRoot");
        [RelayCommand] private Task ProfileAsync() => Shell.Current.GoToAsync(nameof(ProfilePage));
        [RelayCommand] private Task BlocksAsync() => Shell.Current.GoToAsync(nameof(BlockedAccountsPage));
        [RelayCommand] private Task LogoutAsync() => RunAsync(async () =>
        {
            _sessionService.Clear();
            await Shell.Current.GoToAsync("//LoginPage");
        });
        [RelayCommand] private Task DeleteAccountAsync() => RunAsync(async () =>
        {
            bool confirmed = await Shell.Current.DisplayAlertAsync("Delete account?",
                "Your profile and messages you sent will be permanently deleted. This cannot be undone.", "Delete account", "Cancel");
            if (!confirmed) return;
            await _datingService.DeleteAccountAsync();
            _sessionService.Clear();
            await Shell.Current.GoToAsync("//LoginPage");
        });
    }
}
