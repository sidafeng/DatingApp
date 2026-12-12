using Dating.ViewModels;
namespace Dating
{
    public partial class ActivityPage : ContentPage
    {
        private readonly ActivityViewModel _viewModel;
        public ActivityPage(ActivityViewModel viewModel)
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
