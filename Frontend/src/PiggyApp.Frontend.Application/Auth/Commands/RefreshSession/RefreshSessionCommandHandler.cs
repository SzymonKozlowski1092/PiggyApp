using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.RefreshSession
{
    public sealed class RefreshSessionCommandHandler(
        ISecureStorageService secureStorage,
        ISessionRefreshService sessionRefreshService) : IRequestHandler<RefreshSessionCommand, Result>
    {
        public async Task<Result> Handle(RefreshSessionCommand request, CancellationToken ct)
        {
            var session = await secureStorage.GetAuthSessionSnapshotAsync();
            var accessToken = await sessionRefreshService.RefreshAsync(session, ct);
            return !string.IsNullOrWhiteSpace(accessToken)
                ? Result.Success()
                : Result.Failure(new AppError(401,
                    "Nie udało się odświeżyć sesji. Zaloguj się ponownie."));
        }
    }
}
