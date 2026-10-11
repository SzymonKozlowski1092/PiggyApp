using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Platform;
using Microsoft.Maui.Handlers;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Presentation.Extensions;
using PiggyApp.Identity.API.Client.Extensions;
using PiggyApp.Mobile.Extensions;

namespace PiggyApp.Mobile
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
                    fonts.AddFont("Inter.ttf", "Inter");
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddMobile();
            builder.Services.AddApplication();
            // Android emulator reaches the development host through 10.0.2.2; desktop uses localhost.
            // A physical device can supply PIGGYAPP_API_HOST without changing the backend contract.
            var apiHost = Environment.GetEnvironmentVariable("PIGGYAPP_API_HOST")
                ?? (DeviceInfo.Current.Platform == DevicePlatform.Android ? "10.0.2.2" : "localhost");
            builder.Services.AddApiClients(apiHost);
            builder.Services.AddPresentation();

#if ANDROID
            EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
            {
                handler.PlatformView.SetBackground(null);
            });
#endif

#if WINDOWS
            EntryHandler.Mapper.AppendToMapping("FormEntryChrome", (handler, view) =>
            {
                if (view is not PiggyApp.Mobile.Controls.Basics.FormEntry) return;

                // WinUI otherwise draws a second rectangle and focused underline inside
                // our rounded form border. The MAUI control owns the visible focus outline.
                var input = handler.PlatformView;
                var noBorder = new Microsoft.UI.Xaml.Thickness(0);
                var transparent = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
                input.BorderThickness = noBorder;
                input.Padding = noBorder;
                input.Background = transparent;
                input.Resources["TextControlBorderThemeThickness"] = noBorder;
                input.Resources["TextControlBorderThemeThicknessFocused"] = noBorder;
                foreach (var state in new[] { "", "PointerOver", "Focused", "Disabled" })
                {
                    input.Resources[$"TextControlBorderBrush{state}"] = transparent;
                    input.Resources[$"TextControlBackground{state}"] = transparent;
                }
            });
#endif

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
