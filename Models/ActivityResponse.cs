namespace Dating.Models
{
    public class ActivityResponse
    {
        public Guid ActivityId { get; set; }
        public string Kind { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public Guid RelatedAccountId { get; set; }
        public Guid? NotificationId { get; set; }
        public Guid? MatchId { get; set; }
        public Guid? ConversationId { get; set; }
        public DateTimeOffset OccurredAtUtc { get; set; }
        public bool CanViewProfile { get; set; }
        public bool CanSendMessages { get; set; }
        public string Title => Kind switch
        {
            "SentLike" => FirstName is null ? "You sent a like" : $"You liked {FirstName}",
            "Match" => $"You matched with {FirstName}",
            "Message" => $"{FirstName} sent you a message",
            _ => "Activity"
        };
        public string IconSource => Kind == "Match" ? "nav_matches.png" : Kind == "Message" ? "nav_messages.png" : "nav_profile.png";
        public bool CanOpen => Kind == "SentLike" ? CanViewProfile : ConversationId.HasValue || MatchId.HasValue;
        public string ActionText => !CanOpen ? "No longer available" : Kind == "SentLike" ? "View profile" : "Open conversation";
        public string TimeLabel => OccurredAtUtc.LocalDateTime.ToString("MMM d, h:mm tt");
    }
}
