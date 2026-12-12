using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dating.Models;
using Dating.Services;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net;

namespace Dating.ViewModels
{
    public partial class ProfileViewModel : BaseViewModel
    {
        private readonly DatingService _service;
        private readonly AdminService _admin;
        private Guid? _adminAccountId;
        public bool IsOwnProfile => !_adminAccountId.HasValue;
        public string SaveButtonText => IsOwnProfile ? "Save my profile →" : "Save member profile →";
        public string ProfileHeading { get; private set; } = "Your profile.";
        private double? _latitude;
        private double? _longitude;
        public ObservableCollection<InterestChoice> Interests { get; } = new();
        public List<Gender> Genders { get; } = Enum.GetValues<Gender>().ToList();
        [ObservableProperty] [NotifyPropertyChangedFor(nameof(BioCounter))] private string bio = string.Empty;
        public string BioCounter => $"{Bio.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length}/200 words · {Bio.Length}/1,000 characters";
        public ObservableCollection<string> Careers { get; } = new() { "Healthcare / Medical", "Military", "Law Enforcement / Public Safety", "Technology / IT", "Education", "Business / Management", "Finance / Accounting", "Legal", "Engineering", "Construction / Skilled Trades", "Sales / Marketing", "Arts / Entertainment", "Hospitality / Food Service", "Transportation / Logistics", "Government / Public Service", "Student", "Retired", "Other", "Prefer not to say" };
        public List<string> AgeChoices { get; } = Enumerable.Range(18, 103).Select(age => age.ToString()).ToList();
        public ObservableCollection<string> MaximumAgeChoices { get; } = new(Enumerable.Range(18, 103).Select(age => age.ToString()));
        public string[] DistanceChoices { get; } = { "5", "10", "25", "50", "100", "250", "500" };
        [ObservableProperty] private ImageSource photoSource = ImageSource.FromFile("dotnet_bot.png");
        [ObservableProperty] private bool hasSelectedPhoto;
        private byte[]? _selectedPhoto;
        private MemberProfileResponse? _memberInfo;
        [ObservableProperty] private string? datingIntention;
        public string[] DatingIntentions { get; } = ProfileOptions.DatingIntentions;
        public ObservableCollection<ProfileGalleryPhoto> Gallery { get; } = new();
        public ObservableCollection<ProfilePromptDraft> PromptDrafts { get; } = new(Enumerable.Range(0, 3).Select(_ => new ProfilePromptDraft()));
        private async Task LoadGalleryAsync(IEnumerable<ProfilePhotoSummary>? summaries = null)
        {
            if (_memberInfo is null) return;
            summaries ??= await _service.GetGalleryAsync(_memberInfo.AccountId);
            var list = summaries.ToList();
            _memberInfo.Photos = list;
            var cached = Gallery.ToDictionary(p => p.PhotoId);
            var needed = list.Where(p => !cached.TryGetValue(p.PhotoId, out var existing) || existing.HasUploadedImage != p.HasUploadedImage).ToList();
            var loaded = await _service.GetGallerySourcesAsync(_memberInfo.AccountId, needed);
            Gallery.Clear();
            foreach (var photo in list)
                Gallery.Add(new ProfileGalleryPhoto { PhotoId = photo.PhotoId, IsPrimary = photo.IsPrimary, HasUploadedImage = photo.HasUploadedImage, Source = loaded.TryGetValue(photo.PhotoId, out var source) ? source : cached[photo.PhotoId].Source });
            if (_selectedPhoto is null) PhotoSource = Gallery.FirstOrDefault(p => p.IsPrimary)?.Source ?? ImageSource.FromFile("dotnet_bot.png");
        }
        partial void OnMinimumAgeChanged(string value)
        {
            if (!int.TryParse(value, out int min)) return;
            string previousMaximum = MaximumAge;
            MaximumAgeChoices.Clear();
            foreach (int age in Enumerable.Range(min, 121 - min)) MaximumAgeChoices.Add(age.ToString());
            MaximumAge = int.TryParse(previousMaximum, out int max) && max >= min ? previousMaximum : value;
        }
        [ObservableProperty] private string career = string.Empty;
        [ObservableProperty] private Gender? selectedGender;
        [ObservableProperty] private bool preferMale;
        [ObservableProperty] private bool preferFemale;
        [ObservableProperty] private string minimumAge = "18";
        [ObservableProperty] private string maximumAge = "60";
        [ObservableProperty] private string maximumDistance = "100";
        [ObservableProperty] private bool isDiscoveryPaused = true;
        [ObservableProperty] private string locationStatus = "Location not set.";
        public ProfileViewModel(DatingService service, AdminService admin) { _service = service; _admin = admin; }
        public void InitializeAdmin(Guid accountId, string name)
        {
            _adminAccountId = accountId; ProfileHeading = $"Edit {name}'s profile";
            OnPropertyChanged(nameof(IsOwnProfile)); OnPropertyChanged(nameof(SaveButtonText)); OnPropertyChanged(nameof(ProfileHeading));
        }
        public Task LoadAsync() => RunAsync(async () =>
        {
            MyProfileResponse? profile = null;
            try { profile = _adminAccountId.HasValue ? (await _admin.GetAccountAsync(_adminAccountId.Value)).Profile : await _service.GetProfileAsync(); }
            catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.NotFound) { }
            var interests = await _service.GetInterestsAsync();
            Interests.Clear();
            foreach (var interest in interests)
                Interests.Add(new InterestChoice { InterestId = interest.InterestId, Name = interest.Name, IsSelected = profile?.InterestIds.Contains(interest.InterestId) == true });
            _memberInfo = await _service.GetMemberProfileAsync(_adminAccountId?.ToString() ?? "me");
            await LoadGalleryAsync(_memberInfo.Photos);
            if (profile is null) { StatusMessage = IsOwnProfile ? "Complete your profile, upload a photo, and set your device location before enabling discovery." : "This account has no profile yet. You can save a paused draft."; return; }
            Bio = profile.Bio ?? string.Empty;
            DatingIntention = profile.DatingIntention;
            for (int i = 0; i < PromptDrafts.Count; i++)
            {
                PromptDrafts[i].Question = i < profile.Prompts.Count ? profile.Prompts[i].Question : ProfilePromptDraft.Skip;
                PromptDrafts[i].Answer = i < profile.Prompts.Count ? profile.Prompts[i].Answer : string.Empty;
            }
            Career = profile.Career ?? string.Empty;
            if (Career.Length > 0 && !Careers.Contains(Career)) Careers.Add(Career);
            // Gallery loading above selects the saved primary photo.
            SelectedGender = profile.Gender;
            PreferMale = profile.GenderPreferences.Contains(Gender.Male);
            PreferFemale = profile.GenderPreferences.Contains(Gender.Female);
            MinimumAge = profile.PreferredMinAge?.ToString() ?? "18";
            MaximumAge = profile.PreferredMaxAge?.ToString() ?? "60";
            MaximumDistance = DistanceChoices.FirstOrDefault(choice => double.Parse(choice, CultureInfo.InvariantCulture) >= (profile.MaxDistanceKm ?? 100)) ?? "500";
            IsDiscoveryPaused = profile.IsDiscoveryPaused;
            _latitude = profile.Latitude;
            _longitude = profile.Longitude;
            LocationStatus = _latitude.HasValue ? "Location saved. Exact coordinates stay private." : "Location not set.";
        });
        [RelayCommand] private Task UseLocationAsync() => RunAsync(async () =>
        {
            if (!IsOwnProfile) { ErrorMessage = "Admin editing preserves the saved device location."; return; }
            try
            {
                var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(20)));
                if (location is null) { ErrorMessage = "Your device could not determine its location. Check location settings and try again."; return; }
                _latitude = location.Latitude;
                _longitude = location.Longitude;
                LocationStatus = "Device location selected. Save your profile to apply it.";
            }
            catch (PermissionException) { ErrorMessage = "Allow location access in your device settings, then try again."; }
            catch (FeatureNotEnabledException) { ErrorMessage = "Turn on location services in your device settings."; }
            catch (FeatureNotSupportedException) { ErrorMessage = "This device does not support location."; }
        });
        [RelayCommand] private Task ChoosePhotoAsync() => RunAsync(async () =>
        {
            if (!IsOwnProfile) return;
            if (Gallery.Count >= 6) { ErrorMessage = "You already have six photos. Remove one before adding another."; return; }
            var files = await MediaPicker.Default.PickPhotosAsync(new MediaPickerOptions { SelectionLimit = 1 });
            var file = files.FirstOrDefault();
            if (file is null) return;
            await using var stream = await file.OpenReadAsync();
            using var output = new MemoryStream();
            byte[] buffer = new byte[81920];
            int read;
            while ((read = await stream.ReadAsync(buffer)) > 0)
            {
                if (output.Length + read > 5 * 1024 * 1024) { ErrorMessage = "Choose a JPG or PNG photo up to 5 MB."; return; }
                output.Write(buffer, 0, read);
            }
            byte[] bytes = output.ToArray();
            if (bytes.Length == 0) { ErrorMessage = "Choose a non-empty JPG or PNG photo."; return; }
            _selectedPhoto = bytes;
            PhotoSource = ImageSource.FromStream(() => new MemoryStream(bytes, writable: false));
            HasSelectedPhoto = true;
            StatusMessage = "Preview selected. Tap Upload photo to save it.";
        });
        [RelayCommand] private Task UploadPhotoAsync() => RunAsync(async () =>
        {
            if (!IsOwnProfile || _selectedPhoto is null) return;
            await _service.UploadPhotoAsync(_selectedPhoto);
            _selectedPhoto = null; HasSelectedPhoto = false;
            await LoadGalleryAsync();
            StatusMessage = "Photo added to your gallery.";
        });
        [RelayCommand] private Task SetPrimaryPhotoAsync(ProfileGalleryPhoto photo) => RunAsync(async () =>
        {
            if (!IsOwnProfile) return;
            await _service.SetPrimaryPhotoAsync(photo.PhotoId);
            await LoadGalleryAsync(); StatusMessage = "Primary photo updated.";
        });
        [RelayCommand] private Task RemovePhotoAsync(ProfileGalleryPhoto photo) => RunAsync(async () =>
        {
            if (!IsOwnProfile || !await Shell.Current.DisplayAlertAsync("Remove photo?", "Remove this photo from your profile?", "Remove", "Cancel")) return;
            await _service.DeletePhotoAsync(photo.PhotoId);
            await LoadGalleryAsync();
            if (Gallery.Count == 0) IsDiscoveryPaused = true;
            StatusMessage = Gallery.Count == 0 ? "Photo removed. Discovery is paused until you add a photo." : "Photo removed.";
        });
        private async Task MovePhotoAsync(ProfileGalleryPhoto photo, int direction)
        {
            if (!IsOwnProfile) return;
            var ids = Gallery.Select(p => p.PhotoId).ToList();
            int index = ids.IndexOf(photo.PhotoId), next = index + direction;
            if (index < 0 || next < 0 || next >= ids.Count) return;
            (ids[index], ids[next]) = (ids[next], ids[index]);
            await _service.ReorderPhotosAsync(ids); await LoadGalleryAsync();
        }
        [RelayCommand] private Task MovePhotoEarlierAsync(ProfileGalleryPhoto photo) => RunAsync(() => MovePhotoAsync(photo, -1));
        [RelayCommand] private Task MovePhotoLaterAsync(ProfileGalleryPhoto photo) => RunAsync(() => MovePhotoAsync(photo, 1));
        [RelayCommand] private void ClearDatingIntention() => DatingIntention = null;
        private List<ProfilePromptAnswer> ReadPrompts() => PromptDrafts.Where(p => p.Question != ProfilePromptDraft.Skip).Select(p => new ProfilePromptAnswer { Question = p.Question, Answer = p.Answer }).ToList();
        [RelayCommand] private Task PreviewAsync() => RunAsync(async () =>
        {
            if (_memberInfo is null) { ErrorMessage = "Load your profile before previewing."; return; }
            var preview = new MemberProfileResponse
            {
                AccountId = _memberInfo.AccountId, FirstName = _memberInfo.FirstName, Age = _memberInfo.Age,
                Gender = SelectedGender?.ToString(), Bio = Bio, Career = Career, DatingIntention = DatingIntention,
                Prompts = ReadPrompts(), Photos = _memberInfo.Photos,
                Interests = Interests.Where(i => i.IsSelected).Select(i => new InterestResponse { InterestId = i.InterestId, Name = i.Name }).ToList()
            };
            var photos = Gallery.Select(p => p.Source).ToList();
            if (_selectedPhoto is not null) photos.Add(PhotoSource);
            await Shell.Current.GoToAsync(nameof(MemberProfilePage), new Dictionary<string, object> { ["Preview"] = preview, ["PreviewPhotos"] = photos });
        });
        [RelayCommand] private Task UseDemoPhotoAsync() => RunAsync(async () =>
        {
            if (!IsOwnProfile) return;
            await _service.UseDemoPhotoAsync();
            StatusMessage = "The bundled demo photo is now your primary photo.";
        });
        [RelayCommand] private Task SaveAsync() => RunAsync(async () =>
        {
            if (!int.TryParse(MinimumAge, out int min) || !int.TryParse(MaximumAge, out int max) || min < 18 || min > 120 || max < min || max > 120)
            { ErrorMessage = "Enter a minimum age of at least 18 and a maximum age no lower than it."; return; }
            if (!double.TryParse(MaximumDistance, NumberStyles.Float, CultureInfo.InvariantCulture, out double distance) || !double.IsFinite(distance) || distance <= 0 || distance > 500)
            { ErrorMessage = "Select a maximum distance up to 500 km."; return; }
            if (Bio.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length > 200)
            { ErrorMessage = "Bio must contain no more than 200 words."; return; }
            var prompts = ReadPrompts();
            if (prompts.Any(p => string.IsNullOrWhiteSpace(p.Answer) || p.Answer.Length > 300))
            { ErrorMessage = "Answer each selected prompt in up to 300 characters, or select Skip this prompt."; return; }
            if (prompts.Select(p => p.Question).Distinct().Count() != prompts.Count)
            { ErrorMessage = "Choose each prompt question only once."; return; }
            var genders = new List<Gender>();
            if (PreferMale) genders.Add(Gender.Male);
            if (PreferFemale) genders.Add(Gender.Female);
            var request = new UpdateProfileRequest
            {
                Bio = Bio, Career = Career, Gender = SelectedGender, DatingIntention = DatingIntention, Prompts = prompts,
                PreferredMinAge = min, PreferredMaxAge = max, MaxDistanceKm = distance,
                GenderPreferences = genders, IsDiscoveryPaused = IsDiscoveryPaused,
                Latitude = _latitude, Longitude = _longitude,
                InterestIds = Interests.Where(i => i.IsSelected).Select(i => i.InterestId).ToList()
            };
            if (_adminAccountId.HasValue) await _admin.SaveProfileAsync(_adminAccountId.Value, request);
            else await _service.SaveProfileAsync(request);
            StatusMessage = "Profile saved.";
        });
    }
}
