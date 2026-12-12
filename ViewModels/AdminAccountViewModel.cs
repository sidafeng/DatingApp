using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dating.Models;
using Dating.Services;
namespace Dating.ViewModels
{
    public partial class AdminAccountViewModel : BaseViewModel
    {
        private readonly AdminService _admin;
        private readonly SessionService _sessions;
        private Guid _id;
        private string _originalEmail = string.Empty;
        [ObservableProperty] private string firstName = string.Empty;
        [ObservableProperty] private string lastName = string.Empty;
        [ObservableProperty] private string middleInitial = string.Empty;
        [ObservableProperty] private string email = string.Empty;
        [ObservableProperty] private string phoneNumber = string.Empty;
        [ObservableProperty] private DateTime? dateOfBirth;
        [ObservableProperty] private string createdText = string.Empty;
        [ObservableProperty] private string heading = "Edit account";
        [ObservableProperty] private string newPassword = string.Empty;
        [ObservableProperty] [NotifyPropertyChangedFor(nameof(CanManage))] private bool isProtectedAdmin;
        public bool CanManage => !IsProtectedAdmin;
        public AdminAccountViewModel(AdminService admin, SessionService sessions) { _admin = admin; _sessions = sessions; }
        public void Initialize(Guid id) { _id = id; }
        public Task LoadAsync() => RunAsync(async () =>
        {
            var account = await _admin.GetAccountAsync(_id);
            FirstName = account.FirstName; LastName = account.LastName; MiddleInitial = account.MiddleInitial ?? string.Empty;
            Email = _originalEmail = account.Email; PhoneNumber = account.PhoneNumber ?? string.Empty;
            DateOfBirth = account.DateOfBirth.ToDateTime(TimeOnly.MinValue); IsProtectedAdmin = account.IsAdmin;
            Heading = account.IsAdmin ? "Predefined administrator" : $"Edit {account.FirstName}";
            CreatedText = $"Created {account.CreatedAtUtc.LocalDateTime:d}"; NewPassword = string.Empty;
        });
        [RelayCommand] private Task SaveAsync() => RunAsync(async () =>
        {
            if (DateOfBirth is null) { ErrorMessage = "Select a date of birth."; return; }
            var saved = await _admin.SaveAccountAsync(_id, new AdminUpdateAccountRequest
            {
                FirstName = FirstName, LastName = LastName, MiddleInitial = string.IsNullOrWhiteSpace(MiddleInitial) ? null : MiddleInitial,
                Email = Email, PhoneNumber = string.IsNullOrWhiteSpace(PhoneNumber) ? null : PhoneNumber, DateOfBirth = DateOnly.FromDateTime(DateOfBirth.Value)
            });
            var session = await _sessions.GetAsync();
            if (session?.AccountId == _id && !string.Equals(_originalEmail.Trim(), saved.Email, StringComparison.OrdinalIgnoreCase))
            { _sessions.Clear(); await Shell.Current.GoToAsync("//LoginPage"); return; }
            _originalEmail = saved.Email; StatusMessage = "Account details saved.";
        });
        [RelayCommand] private Task ProfileAsync() => Shell.Current.GoToAsync(nameof(ProfilePage), new Dictionary<string, object> { ["AdminAccountId"] = _id, ["AdminName"] = FirstName });
        [RelayCommand] private Task ResetPasswordAsync() => RunAsync(async () =>
        {
            if (!CanManage) return;
            if (NewPassword.Length < 8 || NewPassword.Length > 128) { ErrorMessage = "Password must be between 8 and 128 characters."; return; }
            if (!await Shell.Current.DisplayAlertAsync("Reset password?", $"Reset the password for {Email}? Their existing sessions will stop working.", "Reset password", "Cancel")) return;
            await _admin.ResetPasswordAsync(_id, NewPassword);
            NewPassword = string.Empty; StatusMessage = "Password reset. The user must log in again.";
        });
        [RelayCommand] private Task DeleteAsync() => RunAsync(async () =>
        {
            if (!CanManage) return;
            if (!await Shell.Current.DisplayAlertAsync("Permanently delete account?", $"Delete {Email}, their profile, and all messages they authored? Other participants keep their own messages. This cannot be undone.", "Delete account", "Cancel")) return;
            await _admin.DeleteAccountAsync(_id); await Shell.Current.GoToAsync("..");
        });
    }
}
