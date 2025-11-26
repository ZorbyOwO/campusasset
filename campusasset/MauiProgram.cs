using Microsoft.Extensions.Logging;
using campusasset.ViewModels;
using campusasset.Views;

namespace campusasset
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
            builder.Services.AddLogging(configure => configure.AddDebug());
#endif

            // Register ViewModels
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<SignInViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<ReportAssetViewModel>();
            builder.Services.AddTransient<ViewMyReportsViewModel>();
            builder.Services.AddTransient<AdminDashboardViewModel>();

            // Register Views
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<SignInPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<ReportAssetPage>();
            builder.Services.AddTransient<ViewMyReportsPage>();
            builder.Services.AddTransient<AdminDashboardPage>();

            return builder.Build();
        }
    }
}
