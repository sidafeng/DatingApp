using Dating.ViewModels;
namespace Dating
{
    public partial class AdminAuditPage : ContentPage
    {
        private readonly AdminAuditViewModel _viewModel;
        public AdminAuditPage(AdminAuditViewModel viewModel) { InitializeComponent(); BindingContext = _viewModel = viewModel; }
        protected override async void OnAppearing() { base.OnAppearing(); await _viewModel.RefreshAsync(); }
    }
}
