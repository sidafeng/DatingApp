using Microsoft.Extensions.DependencyInjection;
namespace Dating
{
    public partial class App : Application
    {
        private readonly IServiceProvider _services;
        public App(IServiceProvider services)
        {
            InitializeComponent();
            _services = services;
            UserAppTheme = AppTheme.Dark;
#if ANDROID
            Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.Application.SetWindowSoftInputModeAdjust(this, Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.WindowSoftInputModeAdjust.Resize);
#endif
        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Resolve the shell after application resources have been initialized.
            var shell = _services.GetRequiredService<AppShell>();
            var window = new Window(shell)
            {
                Width = 430, Height = 800, MinimumWidth = 360, MinimumHeight = 640
            };
            window.Activated += (_, _) => shell.SetForeground(true);
            window.Deactivated += (_, _) => shell.SetForeground(false);
            window.Stopped += (_, _) => shell.SetForeground(false);
            window.Destroying += (_, _) => shell.SetForeground(false);
            return window;
        }
    }
}