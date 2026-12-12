using Dating.ViewModels;
namespace Dating
{
    public partial class ProfilePage : ContentPage, IQueryAttributable
    {
        private readonly ProfileViewModel _viewModel;
        private bool _loaded;
        public ProfilePage(ProfileViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
        }
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("AdminAccountId", out var id) && id is Guid accountId)
                _viewModel.InitializeAdmin(accountId, query.TryGetValue("AdminName", out var name) ? name?.ToString() ?? "member" : "member");
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (_loaded) return;
            await _viewModel.LoadAsync();
            _loaded = string.IsNullOrWhiteSpace(_viewModel.ErrorMessage);
        }
    }
}
