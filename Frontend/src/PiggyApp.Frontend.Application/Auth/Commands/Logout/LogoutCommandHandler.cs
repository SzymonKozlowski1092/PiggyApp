using MediatR;
using PiggyApp.Frontend.Contracts.Auth.Requests;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.Logout
{
    internal sealed class LogoutCommandHandler(
        ISecureStorageService secureStorage,
        IAuthApiClient apiClient) : IRequestHandler<LogoutCommand, Result>
    {
        public async Task<Result> Handle(LogoutCommand request, CancellationToken ct)
        {
            var deviceId = await secureStorage.GetDeviceId();
            if(deviceId is null)
            {
                return Result.Failure(
                    new AppError(
                        -1, 
                        "Not found existing deviceId to logout"));
            }

            var result = await apiClient.LogoutAsync(new LogoutRequest(deviceId.Value), ct);
            if(!result.IsSuccess)
            {
                return Result.Failure(
                    new AppError(
                        result.ErrorResponse?.Status ?? -1, 
                        result.ErrorResponse?.Detail ?? "Failed to logout from server"));
            }

            await secureStorage.ClearAuthSessionAsync();

            return Result.Success();
        }
    }
}
