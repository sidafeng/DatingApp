using Dating.ViewModels;
namespace Dating
{
    public partial class AdminAccountPage : ContentPage, IQueryAttributable
    {
        private readonly AdminAccountViewModel _viewModel;
        public AdminAccountPage(AdminAccountViewModel viewModel) { InitializeComponent(); BindingContext = _viewModel = viewModel; }
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        { if (query.TryGetValue("AccountId", out var id) && id is Guid accountId) _viewModel.Initialize(accountId); }
        protected override async void OnAppearing() { base.OnAppearing(); await _viewModel.LoadAsync(); }
        protected override void OnDisappearing() { _viewModel.NewPassword = string.Empty; base.OnDisappearing(); }
    }
}
