using Android.App;
using Android.Content.PM;
using Android.OS;

namespace Dating
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnPause()
        {
            // Release entry focus while its MAUI services are still available.
            CurrentFocus?.ClearFocus();
            base.OnPause();
        }
    }
}
