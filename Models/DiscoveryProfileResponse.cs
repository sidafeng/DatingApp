using Dating.Models;

namespace Dating.Models
{
    public class DiscoveryProfileResponse
    {
        public ImageSource PhotoSource { get; set; } = ImageSource.FromFile("dotnet_bot.png");
        public Guid AccountId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public int Age { get; set; }

        public Gender Gender { get; set; }

        public string? Bio { get; set; }

        public string? Career { get; set; }

        public int ApproximateDistanceKm { get; set; }

        public Guid PrimaryPhotoId { get; set; }

        public List<InterestResponse> Interests { get; set; }
            = new List<InterestResponse>();

        public int SharedInterestCount { get; set; }
    }
}
