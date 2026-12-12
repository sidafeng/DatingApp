using Dating.Models;
using Dating.ViewModels;
namespace Dating
{
    public partial class MemberProfilePage : ContentPage, IQueryAttributable
    {
        private readonly MemberProfileViewModel _viewModel;
        public MemberProfilePage(MemberProfileViewModel viewModel) { InitializeComponent(); BindingContext = _viewModel = viewModel; }
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Preview", out var preview) && preview is MemberProfileResponse profile)
                _viewModel.InitializePreview(profile, query.TryGetValue("PreviewPhotos", out var photos) && photos is List<ImageSource> images ? images : new());
            else if (query.TryGetValue("AccountId", out var id) && id is Guid accountId) _viewModel.Initialize(accountId);
        }
        protected override async void OnAppearing() { base.OnAppearing(); await _viewModel.LoadAsync(); }
    }
}
