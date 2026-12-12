using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dating.Models;
using Dating.Services;

namespace Dating.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly SessionService _sessionService;
        [ObservableProperty] private string email = string.Empty;
        [ObservableProperty] private string password = string.Empty;

        public LoginViewModel(AuthService authService, SessionService sessionService)
        {
            _authService = authService;
            _sessionService = sessionService;
        }

        private bool _attemptedRestore;
        public Task RestoreAsync() => RunAsync(async () =>
        {
            if (_attemptedRestore) return;
            _attemptedRestore = true;
            var session = await _sessionService.GetAsync();
            if (session is not null) await Shell.Current.GoToAsync(session.IsAdmin ? "//AdminRoot" : "//MainPage");
        });

        [RelayCommand]
        private Task LoginAsync() => RunAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Please enter your email and password.";
                return;
            }
            var session = await _authService.LoginAsync(new LoginRequest { Email = Email.Trim(), Password = Password });
            session.Email = Email.Trim();
            await _sessionService.SaveAsync(session);
            Password = string.Empty;
            await Shell.Current.GoToAsync(session.IsAdmin ? "//AdminRoot" : "//MainPage");
        });
    }
}
