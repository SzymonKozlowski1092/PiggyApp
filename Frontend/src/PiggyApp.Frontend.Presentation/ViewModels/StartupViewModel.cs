using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Commands.RefreshSession;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;

namespace PiggyApp.Frontend.Presentation.ViewModels
{
    public partial class StartupViewModel(
            ISecureStorageService secureStorageService,
            IMediator mediator,
            IShellService shellService)
    {
        public async Task InitializeAsync()
        {
            try
            {
                var accessExpiresAt = await secureStorageService.GetAccessTokenExpiresAtAsync();

                if (accessExpiresAt > DateTime.UtcNow)
                {
                    await shellService.SwitchToAppShellAsync();
                    return;
                }

                var refreshExpiresAt = await secureStorageService.GetRefreshTokenExpiresAtAsync();

                if (refreshExpiresAt <= DateTime.UtcNow)
                {
                    await shellService.SwitchToAuthShellAsync();
                    return;
                }

                var refreshToken = await secureStorageService.GetRefreshTokenAsync();

                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    await shellService.SwitchToAuthShellAsync();
                    return;
                }

                var result = await mediator.Send(new RefreshSessionCommand(refreshToken));

                if (result.IsSuccess) 
                {
                    await shellService.SwitchToAppShellAsync();
                    return;
                }

                await shellService.SwitchToAuthShellAsync();
            }
            catch
            {
                await shellService.SwitchToAuthShellAsync();
            }
        }
    }
}
