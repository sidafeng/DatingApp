namespace Dating.Models
{
    public class MatchResponse
    {
        public ImageSource PhotoSource { get; set; } = ImageSource.FromFile("dotnet_bot.png");
        public Guid NotificationId { get; set; }
        public bool IsNew { get; set; }
        public Guid MatchId { get; set; }

        public Guid OtherAccountId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public DateTimeOffset MatchedAtUtc { get; set; }
    }
}
