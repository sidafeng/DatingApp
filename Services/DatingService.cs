using Dating.Models;

namespace Dating.Services
{
    public class DatingService
    {
        private readonly ApiClient _api;
        public DatingService(ApiClient api) { _api = api; }

        public Task<List<DiscoveryProfileResponse>> DiscoverAsync(int page = 1) => _api.SendAsync<List<DiscoveryProfileResponse>>(HttpMethod.Get, $"api/discovery?page={page}");
        public Task<List<ActivityResponse>> GetActivityAsync(int page = 1) => _api.SendAsync<List<ActivityResponse>>(HttpMethod.Get, $"api/activity?page={page}");
        public Task<LikeProfileResponse> LikeAsync(Guid accountId) => _api.SendAsync<LikeProfileResponse>(HttpMethod.Put, $"api/likes/{accountId}");
        public Task<List<MatchResponse>> GetMatchesAsync(int page = 1) => _api.SendAsync<List<MatchResponse>>(HttpMethod.Get, $"api/matches?page={page}&pageSize=100");
        public Task<MatchNotificationResponse> GetMatchNotificationsAsync() => _api.SendAsync<MatchNotificationResponse>(HttpMethod.Get, "api/matches/notifications");
        public Task MarkMatchesSeenAsync(IEnumerable<MatchResponse> matches) => _api.SendAsync(HttpMethod.Put, "api/matches/seen", new { Matches = matches.Select(match => new { match.MatchId, match.NotificationId }).ToList() });
        public Task UnmatchAsync(Guid matchId) => _api.SendAsync(HttpMethod.Delete, $"api/matches/{matchId}");
        public Task BlockAsync(Guid accountId) => _api.SendAsync(HttpMethod.Put, $"api/blocks/{accountId}");
        public Task UnblockAsync(Guid accountId) => _api.SendAsync(HttpMethod.Delete, $"api/blocks/{accountId}");
        public Task<List<BlockedAccountResponse>> GetBlocksAsync(int page = 1) => _api.SendAsync<List<BlockedAccountResponse>>(HttpMethod.Get, $"api/blocks?page={page}&pageSize=100");
        public Task<List<ConversationResponse>> GetConversationsAsync() => _api.SendAsync<List<ConversationResponse>>(HttpMethod.Get, "api/conversations");
        public Task<UnreadCountResponse> GetUnreadCountAsync() => _api.SendAsync<UnreadCountResponse>(HttpMethod.Get, "api/conversations/unread-count");
        public Task MarkConversationReadAsync(Guid conversationId, List<Guid> messageIds) => _api.SendAsync(HttpMethod.Put, $"api/conversations/{conversationId}/read", new { MessageIds = messageIds });
        public Task<OpenConversationResponse> OpenConversationAsync(Guid matchId) => _api.SendAsync<OpenConversationResponse>(HttpMethod.Put, $"api/conversations/for-match/{matchId}");
        public Task<List<MessageResponse>> GetMessagesAsync(Guid conversationId, Guid? before = null) => _api.SendAsync<List<MessageResponse>>(HttpMethod.Get, $"api/conversations/{conversationId}/messages" + (before.HasValue ? $"?beforeMessageId={before}" : string.Empty));
        public Task<MessageResponse> SendMessageAsync(Guid conversationId, string content) => _api.SendAsync<MessageResponse>(HttpMethod.Post, $"api/conversations/{conversationId}/messages", new SendMessageRequest { Content = content });
        public Task<MyProfileResponse> GetProfileAsync() => _api.SendAsync<MyProfileResponse>(HttpMethod.Get, "api/profiles/me");
        public Task<MyProfileResponse> SaveProfileAsync(UpdateProfileRequest request) => _api.SendAsync<MyProfileResponse>(HttpMethod.Put, "api/profiles/me", request);
        public Task<List<InterestResponse>> GetInterestsAsync() => _api.SendAsync<List<InterestResponse>>(HttpMethod.Get, "api/interests");
        public Task UseDemoPhotoAsync() => _api.SendAsync(HttpMethod.Put, "api/profiles/me/demo-photo");
        public async Task UploadPhotoAsync(byte[] bytes)
        {
            using var content = new MultipartFormDataContent();
            var image = new ByteArrayContent(bytes);
            image.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
            content.Add(image, "file", "profile-photo");
            await _api.SendAsync(HttpMethod.Post, "api/profile-photos/me", content);
        }
        public async Task<ImageSource> GetPhotoAsync(Guid accountId, Guid? photoId = null)
        {
            try
            {
                byte[] bytes = await _api.GetBytesAsync($"api/profile-photos/{accountId}" + (photoId.HasValue ? $"/photos/{photoId}" : string.Empty));
                return ImageSource.FromStream(() => new MemoryStream(bytes, writable: false));
            }
            catch (HttpRequestException exception) when (exception.StatusCode == System.Net.HttpStatusCode.NotFound)
            { return ImageSource.FromFile("dotnet_bot.png"); }
        }
        public async Task<Dictionary<Guid, ImageSource>> GetPhotosAsync(IEnumerable<Guid> accountIds)
        {
            var result = new Dictionary<Guid, ImageSource>();
            foreach (var batch in accountIds.Distinct().Chunk(4))
            {
                var photos = await Task.WhenAll(batch.Select(async id => (Id: id, Source: await GetPhotoAsync(id))));
                foreach (var photo in photos) result[photo.Id] = photo.Source;
            }
            return result;
        }
        public async Task<Dictionary<Guid, ImageSource>> GetGallerySourcesAsync(Guid accountId, IEnumerable<ProfilePhotoSummary> summaries)
        {
            var result = new Dictionary<Guid, ImageSource>();
            foreach (var batch in summaries.Chunk(4))
            {
                var loaded = await Task.WhenAll(batch.Select(async photo => (photo.PhotoId, Source: photo.HasUploadedImage ? await GetPhotoAsync(accountId, photo.PhotoId) : ImageSource.FromFile("dotnet_bot.png"))));
                foreach (var photo in loaded) result[photo.PhotoId] = photo.Source;
            }
            return result;
        }
        public Task<MemberProfileResponse> GetMemberProfileAsync(string accountId = "me") => _api.SendAsync<MemberProfileResponse>(HttpMethod.Get, $"api/member-profiles/{accountId}");
        public Task<List<ProfilePhotoSummary>> GetGalleryAsync(Guid accountId) => _api.SendAsync<List<ProfilePhotoSummary>>(HttpMethod.Get, $"api/profile-photos/{accountId}/gallery");
        public Task SetPrimaryPhotoAsync(Guid photoId) => _api.SendAsync(HttpMethod.Put, $"api/profile-photos/me/{photoId}/primary");
        public Task DeletePhotoAsync(Guid photoId) => _api.SendAsync(HttpMethod.Delete, $"api/profile-photos/me/{photoId}");
        public Task ReorderPhotosAsync(List<Guid> ids) => _api.SendAsync(HttpMethod.Put, "api/profile-photos/me/order", new PhotoOrderRequest { PhotoIds = ids });
        public Task DeleteAccountAsync() => _api.SendAsync(HttpMethod.Delete, "api/accounts/me");
    }
}
