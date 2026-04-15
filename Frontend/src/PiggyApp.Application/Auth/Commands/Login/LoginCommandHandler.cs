using MediatR;
using PiggyApp.Api.Contracts.Auth.Requests;
using PiggyApp.Application.Abstractions.Auth;
using PiggyApp.Application.Abstractions.Storage;
using PiggyApp.Application.Common.Result;

namespace PiggyApp.Application.Auth.Commands.Login
{
    public sealed class LoginCommandHandler(
        ISecureStorageService secureStorage, 
        IAuthApiClient authClient) : IRequestHandler<LoginCommand, Result>
    {
        public async Task<Result> Handle(LoginCommand loginCommand, CancellationToken ct)
        {
            var deviceId = await secureStorage.GetOrCreateDeviceId();

            var apiResult = await authClient.Login(
                new LoginRequest(
                    loginCommand.Email, 
                    loginCommand.Password, 
                    deviceId), ct);
            if (!apiResult.IsSuccess)
            {
                return Result.Failure(
                    $"|{apiResult.ErrorResponse!.Title}| {apiResult.ErrorResponse.Detail}"
                    ?? "An error occurred during login.");
            }

            await secureStorage.SaveAuthSessionAsync(apiResult.Data!);

            return Result.Success();
        }
    }
}
