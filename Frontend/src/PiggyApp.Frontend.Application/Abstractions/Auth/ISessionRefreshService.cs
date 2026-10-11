using PiggyApp.Frontend.Application.Abstractions.Storage;

namespace PiggyApp.Frontend.Application.Abstractions.Auth;

public interface ISessionRefreshService
{
    Task<string?> RefreshAsync(AuthSessionSnapshot session, CancellationToken ct = default);
}
