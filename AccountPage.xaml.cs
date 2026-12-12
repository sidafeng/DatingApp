using Dating.ViewModels;
namespace Dating
{
    public partial class AccountPage : ContentPage
    {
        private readonly HomeViewModel _viewModel;
        public AccountPage(HomeViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadAsync();
        }
    }
}
