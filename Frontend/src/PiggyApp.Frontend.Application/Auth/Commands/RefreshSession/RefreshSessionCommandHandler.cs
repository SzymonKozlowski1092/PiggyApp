using AutoMapper;
using MediatR;
using PiggyApp.Frontend.Contracts.Auth.Requests;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.RefreshSession
{
    public sealed class RefreshSessionCommandHandler(
        ISecureStorageService secureStorage,
        IAuthApiClient authClient) : IRequestHandler<RefreshSessionCommand, Result>
    {
        public async Task<Result> Handle(RefreshSessionCommand request, CancellationToken ct)
        {
            var apiResult = await authClient.RefreshSessionAsync(new RefreshSessionRequest(request.RefreshToken), ct);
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
