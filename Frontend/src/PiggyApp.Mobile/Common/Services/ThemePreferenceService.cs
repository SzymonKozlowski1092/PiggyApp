using PiggyApp.Frontend.Presentation.Abstractions.Preferences;

namespace PiggyApp.Mobile.Common.Services;

public sealed class ThemePreferenceService : IThemePreferenceService
{
    private const string PreferenceKey = "appearance.dark-mode";

    public ThemePreferenceService()
    {
        ApplyTheme(IsDarkMode);
    }

    // Figma adaptation: UserPreferences API has no theme field or update endpoint;
    // appearance is a device preference and is never submitted as a server update.
    public bool IsDarkMode
    {
        get => Preferences.Default.Get(PreferenceKey, Microsoft.Maui.Controls.Application.Current?.RequestedTheme == AppTheme.Dark);
        set
        {
            Preferences.Default.Set(PreferenceKey, value);
            ApplyTheme(value);
        }
    }

    private static void ApplyTheme(bool darkMode)
    {
        if (Microsoft.Maui.Controls.Application.Current is { } app)
            app.UserAppTheme = darkMode ? AppTheme.Dark : AppTheme.Light;
    }
}
