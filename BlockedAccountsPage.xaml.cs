using Dating.ViewModels;
namespace Dating
{
    public partial class BlockedAccountsPage : ContentPage
    {
        private readonly BlockedAccountsViewModel _viewModel;
        public BlockedAccountsPage(BlockedAccountsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.RefreshAsync();
        }
    }
}
