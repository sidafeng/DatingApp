namespace Dating.Models
{
    public class ProfileGalleryPhoto
    {
        public Guid PhotoId { get; set; }
        public ImageSource Source { get; set; } = ImageSource.FromFile("dotnet_bot.png");
        public bool HasUploadedImage { get; set; }
        public bool IsPrimary { get; set; }
        public string Caption => IsPrimary ? "Primary photo" : "Gallery photo";
    }
}
