using PiggyApp.Mobile.Views;

namespace PiggyApp.Mobile
{
    public partial class App : Microsoft.Maui.Controls.Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            _ = _serviceProvider.GetRequiredService<PiggyApp.Frontend.Presentation.Abstractions.Preferences.IThemePreferenceService>();
            var window = new Window(_serviceProvider.GetRequiredService<StartupPage>())
            {
                Title = "PiggyApp",
                MinimumWidth = 320,
                MinimumHeight = 480
            };
#if WINDOWS
            // Start with the mobile layout while keeping the desktop window resizable.
            window.Width = 430;
            window.Height = 840;
#endif
            return window;
        }
    }
}
