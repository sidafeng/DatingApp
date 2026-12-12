using Dating.Models;
namespace Dating.Services
{
    public class AdminService
    {
        private readonly ApiClient _api;
        public AdminService(ApiClient api) { _api = api; }
        public Task<AdminAccountListResponse> GetAccountsAsync(string search, int page = 1, int pageSize = 10) => _api.SendAsync<AdminAccountListResponse>(HttpMethod.Get, $"api/admin/accounts?search={Uri.EscapeDataString(search)}&page={page}&pageSize={pageSize}");
        public Task<AdminAccountResponse> GetAccountAsync(Guid id) => _api.SendAsync<AdminAccountResponse>(HttpMethod.Get, $"api/admin/accounts/{id}");
        public Task<AdminAccountResponse> SaveAccountAsync(Guid id, AdminUpdateAccountRequest request) => _api.SendAsync<AdminAccountResponse>(HttpMethod.Put, $"api/admin/accounts/{id}", request);
        public Task<MyProfileResponse> SaveProfileAsync(Guid id, UpdateProfileRequest request) => _api.SendAsync<MyProfileResponse>(HttpMethod.Put, $"api/admin/accounts/{id}/profile", request);
        public Task ResetPasswordAsync(Guid id, string password) => _api.SendAsync(HttpMethod.Post, $"api/admin/accounts/{id}/reset-password", new AdminResetPasswordRequest { NewPassword = password });
        public Task DeleteAccountAsync(Guid id) => _api.SendAsync(HttpMethod.Delete, $"api/admin/accounts/{id}");
        public Task<List<AdminAuditResponse>> GetAuditAsync() => _api.SendAsync<List<AdminAuditResponse>>(HttpMethod.Get, "api/admin/audit");
    }
}
