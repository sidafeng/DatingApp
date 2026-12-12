using Dating.ViewModels;
namespace Dating
{
    public partial class ConversationsPage : ContentPage
    {
        private readonly ConversationsViewModel _viewModel;
        private readonly IDispatcherTimer _timer;
        private bool _visible;
        public ConversationsPage(ConversationsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromSeconds(5);
            _timer.Tick += async (_, _) =>
            {
                if (Shell.Current is AppShell { IsForeground: true }) await _viewModel.PollAsync();
            };
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            _visible = true;
            await _viewModel.RefreshAsync();
            if (_visible) _timer.Start();
        }
        protected override void OnDisappearing()
        {
            _visible = false;
            _timer.Stop();
            base.OnDisappearing();
        }
    }
}
