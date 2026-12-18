using MauiDemoApp.Services;
using MauiDemoApp.ViewModels;
using MauiDemoApp.Views;
using Microsoft.Extensions.Logging;

namespace MauiDemoApp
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
            builder.Services.AddSingleton<OstosService>();
            builder.Services.AddSingleton<OstosRepo>();

            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<AddOstosViewModel>();
            builder.Services.AddTransient<EditOstosViewModel>();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AddOstosPage>();
            builder.Services.AddTransient<EditOstosPage>();

            return builder.Build();
        }
    }
}
