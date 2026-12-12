using System.ComponentModel.DataAnnotations;

namespace Dating.Models
{
    public class SendMessageRequest
    {
        [Required(AllowEmptyStrings = true)]
        [MaxLength(5000)]
        public string Content { get; set; } = string.Empty;
    }
}
