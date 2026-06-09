using MediatR;
using PiggyApp.Frontend.Contracts.Auth.Requests;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.Login
{
    public sealed class LoginCommandHandler(
        ISecureStorageService secureStorage, 
        IAuthApiClient authClient) : IRequestHandler<LoginCommand, Result>
    {
        public async Task<Result> Handle(LoginCommand loginCommand, CancellationToken ct)
        {
            var deviceId = await secureStorage.GetOrCreateDeviceId();

            var apiResult = await authClient.LoginAsync(
                new LoginRequest(
                    loginCommand.Email, 
                    loginCommand.Password, 
                    deviceId), ct);
            if (!apiResult.IsSuccess)
            {
                return Result.Failure(new AppError(
                    apiResult.ErrorResponse?.Status ?? -1,
                    $"|{apiResult.ErrorResponse?.Title}| {apiResult.ErrorResponse?.Detail}"
                    ?? "An error occurred during login."));
            }

            await secureStorage.SaveAuthSessionAsync(apiResult.Data!);

            return Result.Success();
        }
    }
}
