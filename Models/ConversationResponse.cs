namespace Dating.Models
{
    public class ConversationResponse
    {
        public ImageSource PhotoSource { get; set; } = ImageSource.FromFile("dotnet_bot.png");
        public Guid ConversationId { get; set; }

        public Guid? OtherAccountId { get; set; }

        public string? OtherFirstName { get; set; }

        public int UnreadCount { get; set; }
        public bool HasUnread => UnreadCount > 0;
        public string UnreadLabel => UnreadCount > 99 ? "99+ new" : $"{UnreadCount} new";

        public bool CanSendMessages { get; set; }

        public MessageResponse? LastMessage { get; set; }

        public DateTimeOffset CreatedAtUtc { get; set; }
        public string DisplayName => OtherFirstName ?? "Deleted account";
        public string Preview => LastMessage?.Content ?? "Be the first to say hello.";
        public string ConnectionStatus => CanSendMessages ? "Your connection" : "Read-only conversation";
        public string ActivityTime
        {
            get
            {
                var time = (LastMessage?.SentAtUtc ?? CreatedAtUtc).LocalDateTime;
                return time.Date == DateTime.Today ? time.ToString("HH:mm") : time.ToString("dd MMM");
            }
        }
    }
}
