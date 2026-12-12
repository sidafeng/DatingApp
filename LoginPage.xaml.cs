


using Dating.ViewModels;

namespace Dating;

public partial class LoginPage : ContentPage
{
    private readonly LoginViewModel _viewModel;
	public LoginPage(LoginViewModel vm)
	{
		InitializeComponent();
        BindingContext = _viewModel = vm;
        Loaded += OnLoaded;
	}

    private async void OnForgotPasswordTapped(object? sender, TappedEventArgs e)
    {
        await DisplayAlertAsync("Account recovery", "Password recovery is deferred for this local demo.", "OK");

    }

    private async void OnCreateAccountTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RegisterPage));
    }


    private void OnLoaded(object? sender, EventArgs args)
    {
        Loaded -= OnLoaded;
        Dispatcher.Dispatch(async () => await _viewModel.RestoreAsync());
    }
}