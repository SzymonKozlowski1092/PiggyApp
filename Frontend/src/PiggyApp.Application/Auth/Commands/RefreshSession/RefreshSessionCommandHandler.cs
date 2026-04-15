using AutoMapper;
using MediatR;
using PiggyApp.Api.Contracts.Auth.Requests;
using PiggyApp.Application.Abstractions.Auth;
using PiggyApp.Application.Abstractions.Storage;
using PiggyApp.Application.Common.Result;

namespace PiggyApp.Application.Auth.Commands.RefreshSession
{
    public sealed class RefreshSessionCommandHandler(
        ISecureStorageService secureStorage,
        IAuthApiClient authClient) : IRequestHandler<RefreshSessionCommand, Result>
    {
        public async Task<Result> Handle(RefreshSessionCommand request, CancellationToken ct)
        {
            var apiResult = await authClient.RefreshSession(new RefreshSessionRequest(request.RefreshToken), ct);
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
