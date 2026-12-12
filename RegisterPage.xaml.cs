using Dating.ViewModels;


namespace Dating;

public partial class RegisterPage : ContentPage

{

    private readonly RegisterViewModel _viewModel;

    public RegisterPage(RegisterViewModel vm)
	{
		InitializeComponent();
        _viewModel = vm;
        BindingContext = vm;
	}


    private void OnConfirmPasswordUnfocused(object? sender, FocusEventArgs e)
    {
        _viewModel.ValidatePasswords();
    }
    private async void OnBackToLoginClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//LoginPage");
    }
}

