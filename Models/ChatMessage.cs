namespace Dating.Models
{
    public class ChatMessage
    {
        public Guid MessageId { get; set; }
        public bool IsMine { get; set; }
        public string Content { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
    }
}
