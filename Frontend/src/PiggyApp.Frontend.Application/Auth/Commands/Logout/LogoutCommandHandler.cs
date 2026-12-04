using MediatR;
using PiggyApp.Frontend.Contracts.Auth.Requests;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;

namespace PiggyApp.Frontend.Application.Auth.Commands.Logout
{
    internal sealed class LogoutCommandHandler(
        ISecureStorageService secureStorage,
        IAuthApiClient apiClient) : IRequestHandler<LogoutCommand, Result>
    {
        public async Task<Result> Handle(LogoutCommand request, CancellationToken ct)
        {
            if (request.AllDevices)
            {
                var result = await apiClient.LogoutAllDevicesAsync(ct);
                if (!result.IsSuccess)
                {
                    return Result.Failure(result.ToAppError(
                        "Nie udało się wylogować ze wszystkich urządzeń. Spróbuj ponownie.",
                        includeServerDetails: false));
                }
            }
            else if (await secureStorage.GetDeviceId() is Guid deviceId)
            {
                var result = await apiClient.LogoutAsync(new LogoutRequest(deviceId), ct);
                if (!result.IsSuccess)
                {
                    return Result.Failure(
                        result.ToAppError("Nie udało się wylogować. Sprawdź połączenie i spróbuj ponownie."));
                }
            }

            await secureStorage.ClearAuthSessionAsync();

            return Result.Success();
        }
    }
}
