using Dating.ViewModels;
namespace Dating
{
    public partial class AdminConsolePage : ContentPage
    {
        private readonly AdminConsoleViewModel _viewModel;
        public AdminConsolePage(AdminConsoleViewModel viewModel) { InitializeComponent(); BindingContext = _viewModel = viewModel; }
        protected override async void OnAppearing() { base.OnAppearing(); await _viewModel.SearchAsync(); }
    }
}
