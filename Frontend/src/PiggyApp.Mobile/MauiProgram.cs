using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Platform;
using Microsoft.Maui.Handlers;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Infrastructure.Extensions;
using PiggyApp.Frontend.Presentation.Extensions;
using PiggyApp.Mobile.Extensions;
using System.Reflection;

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
            builder.Services.AddApiClients(GetApiBaseUrl());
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

        private static string GetApiBaseUrl()
        {
            const string setting = "PIGGYAPP_API_BASE_URL";
            var runtimeUrl = Environment.GetEnvironmentVariable(setting);
            if (!string.IsNullOrWhiteSpace(runtimeUrl))
            {
                return runtimeUrl;
            }

            var packagedUrl = typeof(MauiProgram).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .SingleOrDefault(attribute => attribute.Key == setting)?.Value;

            return packagedUrl ?? (DeviceInfo.Current.Platform == DevicePlatform.Android
                ? "http://10.0.2.2:8081"
                : "http://localhost:8081");
        }
    }
}
