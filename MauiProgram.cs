using Dating.Services;
using Dating.ViewModels;
using Microsoft.Extensions.Logging;
//using Windows.Security.Cryptography.Certificates;

namespace Dating
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

#if ANDROID
            builder.ConfigureMauiHandlers(handlers => handlers.AddHandler(typeof(DatePicker), typeof(Dating.Platforms.Android.ContrastDatePickerHandler)));
#endif
            builder.Services.AddSingleton<SessionService>();
            builder.Services.AddSingleton(_ => ApiConfiguration.CreateHttpClient());
            builder.Services.AddTransient<AuthService>();
            builder.Services.AddTransient<AdminService>();
            builder.Services.AddTransient<AdminConsoleViewModel>();
            builder.Services.AddTransient<AdminAccountViewModel>();
            builder.Services.AddTransient<AdminAuditViewModel>();
            builder.Services.AddTransient<AdminConsolePage>();
            builder.Services.AddTransient<AdminAccountPage>();
            builder.Services.AddTransient<AdminAuditPage>();
            builder.Services.AddTransient<ApiClient>();
            builder.Services.AddTransient<DatingService>();
            builder.Services.AddSingleton<UnreadMessageService>();
            builder.Services.AddSingleton<MatchNotificationService>();
            builder.Services.AddTransient<HomeViewModel>();
            builder.Services.AddTransient<DiscoveryViewModel>();
            builder.Services.AddTransient<MatchesViewModel>();
            builder.Services.AddTransient<ActivityViewModel>();
            builder.Services.AddTransient<ActivityPage>();
            builder.Services.AddTransient<ConversationsViewModel>();
            builder.Services.AddTransient<ChatViewModel>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<BlockedAccountsViewModel>();
            builder.Services.AddTransient<DiscoveryPage>();
            builder.Services.AddTransient<MatchesPage>();
            builder.Services.AddTransient<ConversationsPage>();
            builder.Services.AddTransient<ChatPage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<HelpPage>();
            builder.Services.AddTransient<MemberProfileViewModel>();
            builder.Services.AddTransient<MemberProfilePage>();
            builder.Services.AddTransient<BlockedAccountsPage>();

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AccountPage>();
            builder.Services.AddTransient<AppShell>();

            return builder.Build();
        }
    }
}
