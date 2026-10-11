using System.Net;
using System.Net.Http.Json;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;
using PiggyApp.Frontend.Contracts.Auth.Requests;

namespace PiggyApp.Frontend.Infrastructure.Api.Common;

internal sealed class SessionRefreshService(
    ISecureStorageService secureStorage, IHttpClientFactory clientFactory) : ISessionRefreshService, IDisposable
{
    internal const string HttpClientName = "SessionRefresh";
    private readonly object _sync = new();
    private readonly SemaphoreSlim _refreshGate = new(1, 1);
    private RefreshAttempt? _attempt;
    private AuthSessionSnapshot? _lastOriginal;
    private AuthSessionSnapshot? _lastRefreshed;

    public async Task<string?> RefreshAsync(AuthSessionSnapshot session, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        Task<RefreshResult> refresh;
        lock (_sync)
        {
            if (_attempt is null || _attempt.Original != session ||
                (_attempt.Task.IsCompletedSuccessfully && _attempt.Task.Result.CanRetry))
                _attempt = new(session, RefreshCoreAsync(session));
            refresh = _attempt.Task;
        }

        // One cancelled screen must not interrupt token rotation for other requests.
        // The dedicated HTTP client's timeout bounds the shared operation.
        var result = await refresh.WaitAsync(ct);
        ct.ThrowIfCancellationRequested();
        if (result.Session is null) return null;
        var current = await secureStorage.GetAuthSessionSnapshotAsync();
        return current == result.Session ? current.AccessToken : null;
    }

    private async Task<RefreshResult> RefreshCoreAsync(AuthSessionSnapshot original)
    {
        await _refreshGate.WaitAsync();
        try
        {
            var current = await secureStorage.GetAuthSessionSnapshotAsync();
            if (current != original)
            {
                // Only reuse a rotation of this exact session. A login to another
                // account must never authorize replaying the previous account's work.
                return original == _lastOriginal && current == _lastRefreshed
                    ? new(current, false)
                    : new(null, false);
            }
            if (string.IsNullOrWhiteSpace(original.RefreshToken)) return new(null, false);

            using var client = clientFactory.CreateClient(HttpClientName);
            using var response = await client.PostAsJsonAsync("auth/refresh-session",
                new RefreshSessionRequest(original.RefreshToken));
            if (!response.IsSuccessStatusCode)
                return new(null, response.StatusCode is not (HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden));

            var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (auth is null || string.IsNullOrWhiteSpace(auth.AccessToken) ||
                string.IsNullOrWhiteSpace(auth.RefreshToken) || auth.SessionId == Guid.Empty)
                return new(null, true);

            if (!await secureStorage.TrySaveRefreshedSessionAsync(original, auth)) return new(null, false);
            current = await secureStorage.GetAuthSessionSnapshotAsync();
            if (current.AccessToken != auth.AccessToken || current.RefreshToken != auth.RefreshToken ||
                current.SessionId != auth.SessionId)
                return new(null, false);

            _lastOriginal = original;
            _lastRefreshed = current;
            return new(current, false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.GetType().Name);
            // Keep the stored credentials on transport/time-out/storage failures.
            // A later user operation may try again.
            return new(null, true);
        }
        finally { _refreshGate.Release(); }
    }

    public void Dispose() => _refreshGate.Dispose();

    private sealed record RefreshAttempt(AuthSessionSnapshot Original, Task<RefreshResult> Task);
    private sealed record RefreshResult(AuthSessionSnapshot? Session, bool CanRetry);
}
