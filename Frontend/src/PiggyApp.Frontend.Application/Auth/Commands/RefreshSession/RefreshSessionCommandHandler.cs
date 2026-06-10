using AutoMapper;
using MediatR;
using PiggyApp.Frontend.Contracts.Auth.Requests;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;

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
                return Result.Failure(apiResult.ToAppError(
                    "Nie udało się odświeżyć sesji. Zaloguj się ponownie."));
            }

            await secureStorage.SaveAuthSessionAsync(apiResult.Data!);

            return Result.Success();
        }
    }
}
