using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Mobile.Shells;

namespace PiggyApp.Mobile.Common.Navigation
{
    internal class ShellService : IShellService
    {
        private readonly IServiceProvider _services;

        public ShellService(IServiceProvider services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
        }

        public Task SwitchToAppShellAsync()
        {
            return MainThread.InvokeOnMainThreadAsync(() =>
            {
                var window = Application.Current?.Windows.FirstOrDefault();

                if (window is null)
                {
                    throw new InvalidOperationException("No active window available.");
                }

                window.Page = _services.GetRequiredService<AppShell>();
            });
        }

        public Task SwitchToAuthShellAsync()
        {
            return MainThread.InvokeOnMainThreadAsync(() =>
            {
                var window = Application.Current?.Windows.FirstOrDefault();

                if (window is null)
                {
                    throw new InvalidOperationException("No active window available.");
                }

                window.Page = _services.GetRequiredService<AuthShell>();
            });
        }
    }
}