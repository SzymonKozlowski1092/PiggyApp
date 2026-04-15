using AutoMapper;
using MediatR;
using PiggyApp.Api.Contracts.Auth.Requests;
using PiggyApp.Application.Abstractions.Auth;
using PiggyApp.Application.Abstractions.Storage;
using PiggyApp.Application.Common.Result;

namespace PiggyApp.Application.Auth.Commands.Logout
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
                return Result.Failure("Not found existing deviceId to logout");
            }

            await secureStorage.ClearAuthSessionAsync();
            
            var result = await apiClient.Logout(new LogoutRequest(deviceId.Value), ct);
            if(!result.IsSuccess)
            {
                Result.Failure(result.ErrorResponse?.Detail ?? "Failed to logout from server");
            }

            return Result.Success();
        }
    }
}
