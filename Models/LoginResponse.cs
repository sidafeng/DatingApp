namespace Dating.Models
{
    public class LoginResponse
    {
        public Guid AccountId { get; set; }
        public bool IsAdmin { get; set; }

        public string Email { get; set; } = string.Empty;

        public string AccessToken { get; set; } = string.Empty;

        public DateTimeOffset ExpiresAtUtc { get; set; }
    }
}
