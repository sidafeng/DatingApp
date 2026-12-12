using Dating.ViewModels;
using System.Collections.Specialized;
namespace Dating
{
    public partial class ChatPage : ContentPage, IQueryAttributable
    {
        private readonly ChatViewModel _viewModel;
        private bool _loading;
        private bool _nearBottom = true;
        private readonly IDispatcherTimer _timer;
        public ChatPage(ChatViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
            _viewModel.Messages.CollectionChanged += OnMessagesChanged;
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromSeconds(5);
            _timer.Tick += OnPoll;
        }
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("ConversationId", out var id) && id is Guid conversationId)
                _viewModel.Initialize(conversationId, query.TryGetValue("OtherName", out var name) ? name?.ToString() ?? "Conversation" : "Conversation", query.TryGetValue("CanSend", out var canSend) && canSend is true);
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            _viewModel.IsVisible = true;
            _loading = true;
            await _viewModel.LoadAsync();
            _loading = false;
            ScrollToLatest();
            if (_viewModel.IsVisible) _timer.Start();
        }
        private void OnMessagesChanged(object? sender, NotifyCollectionChangedEventArgs args)
        {
            if (!_loading && _nearBottom && args.Action == NotifyCollectionChangedAction.Add && args.NewStartingIndex == _viewModel.Messages.Count - 1)
                Dispatcher.Dispatch(ScrollToLatest);
        }
        private void ScrollToLatest()
        {
            if (_viewModel.Messages.Count > 0) MessageList.ScrollTo(_viewModel.Messages[^1], position: ScrollToPosition.End, animate: false);
        }
        private async void OnMessagesScrolled(object? sender, ItemsViewScrolledEventArgs args)
        {
            _nearBottom = args.LastVisibleItemIndex >= _viewModel.Messages.Count - 3;
            if (!_loading && args.VerticalDelta < 0 && args.FirstVisibleItemIndex <= 1 && !_viewModel.IsBusy)
                await _viewModel.LoadOlderCommand.ExecuteAsync(null);
        }
        private void OnComposerFocused(object? sender, FocusEventArgs args)
        {
            if (_nearBottom) Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(300), ScrollToLatest);
        }
        private async void OnPoll(object? sender, EventArgs args) => await _viewModel.PollAsync();
        protected override void OnDisappearing()
        {
            _viewModel.IsVisible = false;
            _timer.Stop();
            MessageEditor.Unfocus();
            base.OnDisappearing();
        }
    }
}
