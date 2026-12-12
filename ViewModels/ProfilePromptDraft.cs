using CommunityToolkit.Mvvm.ComponentModel;
using Dating.Models;
namespace Dating.ViewModels
{
    public partial class ProfilePromptDraft : ObservableObject
    {
        public const string Skip = "Skip this prompt";
        public string[] Questions { get; } = new[] { Skip }.Concat(ProfileOptions.PromptQuestions).ToArray();
        [ObservableProperty] private string question = Skip;
        [ObservableProperty] private string answer = string.Empty;
        partial void OnQuestionChanged(string value) { if (value == Skip) Answer = string.Empty; }
    }
}
