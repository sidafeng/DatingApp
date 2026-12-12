using Dating.Models;
using System.Text.Json;

namespace Dating.Services
{
    public class SessionService
    {
        private const string StorageKey = "login_session";

        public event EventHandler? SessionChanged;
        public async Task SaveAsync(LoginResponse session)
        {
            await SecureStorage.Default.SetAsync(StorageKey, JsonSerializer.Serialize(session));
            SessionChanged?.Invoke(this, EventArgs.Empty);
        }

        public async Task<LoginResponse?> GetAsync()
        {
            string? json = await SecureStorage.Default.GetAsync(StorageKey);
            if (string.IsNullOrWhiteSpace(json)) return null;
            LoginResponse? session;
            try { session = JsonSerializer.Deserialize<LoginResponse>(json); }
            catch (JsonException) { Clear(); return null; }
            if (session is null || session.AccountId == Guid.Empty
                || string.IsNullOrWhiteSpace(session.AccessToken)
                || session.ExpiresAtUtc <= DateTimeOffset.UtcNow)
            {
                Clear();
                return null;
            }
            return session;
        }

        public void Clear()
        {
            SecureStorage.Default.Remove(StorageKey);
            SessionChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
