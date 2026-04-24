using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Commands.RefreshSession;
using PiggyApp.Frontend.Mobile.Abstractions.Common.Navigation;
using PiggyApp.Frontend.Mobile.Shells;

namespace PiggyApp.Frontend.Mobile.ViewModels
{
    public partial class StartupViewModel(
            ISecureStorageService secureStorageService,
            IMediator mediator,
            IRootPageService navigationService)
    {
        public async Task InitializeAsync()
        {
            try
            {
                var accessExpiresAt = await secureStorageService.GetAccessTokenExpiresAtAsync();

                if (accessExpiresAt > DateTime.UtcNow)
                {
                    navigationService.SetRootPage(new AppShell());
                    return;
                }

                var refreshExpiresAt = await secureStorageService.GetRefreshTokenExpiresAtAsync();

                if (refreshExpiresAt <= DateTime.UtcNow)
                {
                    navigationService.SetRootPage(new AuthShell());
                    return;
                }

                var refreshToken = await secureStorageService.GetRefreshTokenAsync();

                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    navigationService.SetRootPage(new AuthShell());
                    return;
                }

                var result = await mediator.Send(new RefreshSessionCommand(refreshToken));

                navigationService.SetRootPage(result.IsSuccess ? new AppShell() : new AuthShell());
            }
            catch
            {
                navigationService.SetRootPage(new AuthShell());
            }
        }
    }
}
