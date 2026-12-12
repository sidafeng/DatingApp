namespace Dating.Models
{
    public class MatchNotificationResponse
    {
        public int UnreadCount { get; set; }
        public Guid? LatestNotificationId { get; set; }
        public string? LatestFirstName { get; set; }
    }
}
