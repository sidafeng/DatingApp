using CommunityToolkit.Mvvm.ComponentModel;
using Dating.Models;
using Dating.Services;
using System.Collections.ObjectModel;
namespace Dating.ViewModels
{
    public partial class MemberProfileViewModel : BaseViewModel
    {
        private readonly DatingService _service;
        private Guid _accountId;
        private MemberProfileResponse? _preview;
        private List<ImageSource>? _previewPhotos;
        [ObservableProperty] [NotifyPropertyChangedFor(nameof(Heading))] private MemberProfileResponse profile = new();
        [ObservableProperty] [NotifyPropertyChangedFor(nameof(PhotoCaption))] private int photoPosition;
        [ObservableProperty] private bool isPreview;
        public string Heading => $"{Profile.FirstName}, {Profile.Age}";
        public string PhotoCaption => Photos.Count == 0 || (Photos.Count == 1 && Photos[0].PhotoId == Guid.Empty) ? "No photo yet" : $"Photo {Math.Clamp(PhotoPosition + 1, 1, Math.Max(1, Photos.Count))} of {Photos.Count}";
        public ObservableCollection<ProfileGalleryPhoto> Photos { get; } = new();
        public MemberProfileViewModel(DatingService service) { _service = service; }
        public void Initialize(Guid accountId) { _accountId = accountId; IsPreview = false; }
        public void InitializePreview(MemberProfileResponse profile, List<ImageSource> photos) { _preview = profile; _previewPhotos = photos; IsPreview = true; }
        public Task LoadAsync() => RunAsync(async () =>
        {
            Profile = IsPreview ? _preview! : await _service.GetMemberProfileAsync(_accountId.ToString());
            Photos.Clear(); PhotoPosition = 0;
            if (IsPreview && _previewPhotos is not null)
            {
                for (int i = 0; i < _previewPhotos.Count; i++) Photos.Add(new ProfileGalleryPhoto { PhotoId = i < Profile.Photos.Count ? Profile.Photos[i].PhotoId : Guid.NewGuid(), Source = _previewPhotos[i] });
            }
            else
            {
                var loaded = await _service.GetGallerySourcesAsync(Profile.AccountId, Profile.Photos);
                foreach (var photo in Profile.Photos) Photos.Add(new ProfileGalleryPhoto { PhotoId = photo.PhotoId, IsPrimary = photo.IsPrimary, HasUploadedImage = photo.HasUploadedImage, Source = loaded[photo.PhotoId] });
            }
            if (Photos.Count == 0) Photos.Add(new ProfileGalleryPhoto());
            OnPropertyChanged(nameof(PhotoCaption));
        });
    }
}
