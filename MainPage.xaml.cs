using Dating.ViewModels;
namespace Dating
{
    public partial class MainPage : ContentPage
    {
        private readonly DiscoveryViewModel _viewModel;
        public MainPage(DiscoveryViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.RefreshAsync();
        }
        private async void OnEditPreferencesClicked(object? sender, EventArgs args) => await Shell.Current.GoToAsync(nameof(ProfilePage));
    }
}
