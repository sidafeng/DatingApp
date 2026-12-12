using Dating.Services;
using Dating.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Mail;

namespace Dating.ViewModels
{
    public partial class RegisterViewModel : BaseViewModel
    {
        private readonly AuthService _authService;

        public RegisterViewModel(AuthService authService)
        {
            _authService = authService;
        }
        [ObservableProperty]
        private string firstName = string.Empty;
        [ObservableProperty]
        private string lastName = string.Empty;
        [ObservableProperty]
        private string email = string.Empty;
        [ObservableProperty]
        private string phoneNumber = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Age))]
        private DateTime? dateofBirth;
        [ObservableProperty]
        private string password = string.Empty;
        [ObservableProperty]
        private string confirmPassword = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasAgeError))]
        private string ageError = string.Empty;
        
        public bool HasAgeError => !string.IsNullOrWhiteSpace(AgeError);

        public int? Age
        {
            get
            {
                if (DateofBirth == null)
                {
                    return null;
                }
                int age = DateTime.Today.Year - DateofBirth.Value.Date.Year;

                if (DateTime.Today.Month < DateofBirth.Value.Date.Month || (DateTime.Today.Month == DateofBirth.Value.Date.Month && DateTime.Today.Day < DateofBirth.Value.Date.Day))
                {
                    age--;
                }

                return age;
            }
        }

        partial void OnDateofBirthChanged(DateTime? value)
        {
            if (value is null)
            {
                AgeError = string.Empty;
                return;
            }
            var today = DateTime.Today;
            if (value.Value.Date > today)
            {
                AgeError = "Invalid date of birth.";
            }
            else if (value.Value.Date < today.AddYears(-120))
            {
                AgeError = "Invalid date of birth.";
            }
            else if (Age is int selectedAge && selectedAge < 18)
            {
                AgeError = "You must be at least 18 to create an account.";
            }
            else
            {
                AgeError = string.Empty;
            }
        }


        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasRegistrationError))]
        private string registrationError = string.Empty;

        public bool HasRegistrationError => !string.IsNullOrEmpty(RegistrationError);


        [RelayCommand]
        private async Task CreateAccountAsync()
        {
            if (IsBusy) return;
            RegistrationError = string.Empty;
            Email = Email.Trim();

            if (string.IsNullOrWhiteSpace(FirstName))
            {
                RegistrationError = "Please enter your first name.";
            }
            else if (string.IsNullOrWhiteSpace(LastName))
            {
                RegistrationError = "Please enter your last name.";
            }
            else if (string.IsNullOrWhiteSpace(Email))
            {
                RegistrationError = "Please enter your email.";
            }
            else if (!MailAddress.TryCreate(Email, out var address) || address.Address != Email)
            {
                RegistrationError = "Please enter a valid email address.";
            }


            if (HasRegistrationError)
            {
                return;
            }

            if (DateofBirth is null)
            {
                AgeError = "Please select your date of birth.";
                return;
            }

            if (HasAgeError)
            {
                return;
            }

            ValidatePasswords();

            if (HasPwError)
            {
                return;
            }
            await RunAsync(async () =>
            {
                await _authService.RegisterAsync(new CreateAccountRequest
                {
                    FirstName = FirstName,
                    LastName = LastName,
                    Email = Email,
                    PhoneNumber = string.IsNullOrWhiteSpace(PhoneNumber) ? null : PhoneNumber,
                    DateOfBirth = DateOnly.FromDateTime(DateofBirth.Value),
                    Password = Password
                });
                await Shell.Current.GoToAsync("//LoginPage");
                await Shell.Current.DisplayAlertAsync("Account created", "Your account was created successfully. Log in with your email and password.", "OK");
                Password = string.Empty;
                ConfirmPassword = string.Empty;
            });
            RegistrationError = ErrorMessage;

        }
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasPwError))]
        private string pwError = string.Empty;

        public bool HasPwError => !string.IsNullOrEmpty(PwError);

        public void ValidatePasswords()
        {
            PwError = string.Empty;

            if (string.IsNullOrWhiteSpace(Password))
            {
                PwError = "Please enter a password.";
            }
            else if (Password.Length < 8 || Password.Length > 128)
            {
                PwError = "Password must be between 8 and 128 characters.";
            }
            else if (string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                PwError = "Please confirm your password.";
            }
            else if (Password != ConfirmPassword)
            {
                PwError = "Passwords do not match.";
            }


        }


    }
}
