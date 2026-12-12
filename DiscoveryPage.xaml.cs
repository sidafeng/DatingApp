using Dating.ViewModels;
namespace Dating
{
    public partial class DiscoveryPage : ContentPage
    {
        private readonly DiscoveryViewModel _viewModel;
        public DiscoveryPage(DiscoveryViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
            _viewModel.Profiles.CollectionChanged += (_, args) =>
            {
                if (args.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add && args.NewStartingIndex == 0)
                    Dispatcher.Dispatch(() => { if (_viewModel.Profiles.Count > 0) ProfileList.ScrollTo(_viewModel.Profiles[0], position: ScrollToPosition.Start, animate: false); });
            };
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.RefreshAsync();
        }
        private async void OnViewProfileTapped(object? sender, TappedEventArgs args)
        {
            if (!_viewModel.IsBusy && sender is BindableObject { BindingContext: Dating.Models.DiscoveryProfileResponse profile })
                await _viewModel.ViewProfileCommand.ExecuteAsync(profile);
        }
        private async void OnLikeSwiped(object? sender, SwipedEventArgs args)
        {
            if (!_viewModel.IsBusy && sender is BindableObject { BindingContext: Dating.Models.DiscoveryProfileResponse profile })
                await _viewModel.LikeCommand.ExecuteAsync(profile);
        }
        private async void OnPassSwiped(object? sender, SwipedEventArgs args)
        {
            if (!_viewModel.IsBusy && sender is BindableObject { BindingContext: Dating.Models.DiscoveryProfileResponse profile })
                await _viewModel.PassCommand.ExecuteAsync(profile);
        }
        private async void OnEditPreferencesClicked(object? sender, EventArgs args) => await Shell.Current.GoToAsync(nameof(ProfilePage));
    }
}
