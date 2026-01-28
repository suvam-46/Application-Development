using Microsoft.Extensions.Logging;
using JournalApp.Services;

namespace JournalApp;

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
            });

        builder.Services.AddMauiBlazorWebView();

        // Register your services
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<AnalyticsService>();
        builder.Services.AddSingleton<ExportService>();
        builder.Services.AddSingleton<SecurityService>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}