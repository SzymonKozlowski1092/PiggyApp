using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Platform;
using Microsoft.Maui.Handlers;
using PiggyApp.Api.Client.Extensions;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Mobile.Extensions;
using PiggyApp.Frontend.Mobile.Infrastructure.Extensions;

namespace PiggyApp.Frontend.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddMobile();
            builder.Services.AddApplication();
            builder.Services.AddApiClients("http://10.0.2.2:5121/api/");
            builder.Services.AddMobileInfrastructure();

#if ANDROID
            EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
            {
                handler.PlatformView.SetBackground(null);
            });
#endif

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
