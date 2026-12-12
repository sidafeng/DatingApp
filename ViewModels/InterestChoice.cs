using CommunityToolkit.Mvvm.ComponentModel;
namespace Dating.ViewModels
{
    public partial class InterestChoice : ObservableObject
    {
        public Guid InterestId { get; set; }
        public string Name { get; set; } = string.Empty;
        [ObservableProperty] private bool isSelected;
    }
}
