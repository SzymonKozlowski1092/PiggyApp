using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.Threads;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Profile;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;
using PiggyApp.Frontend.Contracts.Auth.Requests;
using PiggyApp.Frontend.Contracts.Expenses.Requests;
using PiggyApp.Frontend.Contracts.Expenses.Responses;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Infrastructure.Extensions;

internal static class SessionRefreshChecks
{
    private const string OldAccess = "fake-expired-access";
    private const string NewAccess = "fake-renewed-access";
    private const string OldRefresh = "fake-original-refresh";
    private const string NewRefresh = "fake-rotated-refresh";
    private const string RefreshPath = "/api/auth/refresh-session";
    private static readonly Guid UserId = Guid.Parse("c48cbbd0-cef9-44f6-aee9-e43c2b97d3c8");
    private static readonly Guid ThreadId = Guid.Parse("69b3938e-3198-4c31-a3e9-b4391a941b4f");
    private static readonly Guid OtherId = Guid.Parse("b760ad27-6ae9-4edc-9468-8db058e273b2");
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly AuthResponse RenewedSession = new(NewAccess, NewRefresh,
        DateTimeOffset.UtcNow.AddMinutes(15), DateTimeOffset.UtcNow.AddDays(7),
        Guid.Parse("9ba416fd-744c-4964-b22e-e1c2d36a88c7"));

    public static async Task<int> RunAsync()
    {
        var passed = 0;
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException(name);
            Console.WriteLine($"PASS {name}");
            passed++;
        }

        await CheckSuccessfulRefreshAsync(Check);
        await CheckConcurrentRefreshAsync(Check);
        await CheckWriteReplayAsync(Check, HttpMethod.Post);
        await CheckWriteReplayAsync(Check, HttpMethod.Patch);
        await CheckFailureBoundariesAsync(Check);
        await CheckAuthEndpointsAsync(Check);
        await CheckCancellationAsync(Check);
        await CheckSessionReplacementAsync(Check);
        return passed;
    }

    private static async Task CheckSuccessfulRefreshAsync(Action<bool, string> check)
    {
        var session = new RotatingSession();
        var boundary = new RecordingBoundary((request, _) => Task.FromResult(
            request.Uri.AbsolutePath == RefreshPath ? Json(RenewedSession) :
            request.Bearer == OldAccess ? Problem(HttpStatusCode.Unauthorized) : Profile()));
        using var provider = Provider(session, boundary);
        var result = await provider.GetRequiredService<IProfileApiClient>().GetByIdAsync(UserId);
        var original = boundary.ProtectedRequests;
        check(result.IsSuccess && result.Data?.Username == "Renewed profile" && original.Length == 2 &&
              original[0].Bearer == OldAccess && original[1].Bearer == NewAccess && boundary.RefreshRequests.Length == 1,
            "An authenticated GET retries once with the renewed bearer token after an initial 401");
        check(session.SaveCount == 1 && session.Stored == RenewedSession,
            "Successful automatic refresh stores the rotated access and refresh tokens, expirations and session ID");
        var refresh = boundary.RefreshRequests.Single();
        var body = JsonSerializer.Deserialize<RefreshSessionRequest>(refresh.Body!, JsonOptions);
        check(refresh.Method == HttpMethod.Post && refresh.Uri.AbsoluteUri == $"{ContractApi.BaseUrl}{RefreshPath}" &&
              refresh.Bearer is null &&
              body?.RefreshToken == OldRefresh,
            "Automatic refresh uses the shared backend URL and refresh endpoint without bearer authentication or recursion");
    }

    private static async Task CheckConcurrentRefreshAsync(Action<bool, string> check)
    {
        var session = new RotatingSession();
        var bothStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var expiredRequests = 0;
        var boundary = new RecordingBoundary(async (request, ct) =>
        {
            if (request.Uri.AbsolutePath == RefreshPath) return Json(RenewedSession);
            if (request.Bearer == OldAccess)
            {
                if (Interlocked.Increment(ref expiredRequests) == 2) bothStarted.TrySetResult();
                await bothStarted.Task.WaitAsync(ct);
                return Problem(HttpStatusCode.Unauthorized);
            }
            return request.Uri.AbsolutePath == $"/api/profiles/{UserId}" ? Profile() : Json(new ThreadDetailsResponseDto(
                ThreadId, "Shared refresh", "PLN", new(1, "GROUP", "Group"), DateTimeOffset.UnixEpoch, []));
        });
        using var provider = Provider(session, boundary);
        var profile = provider.GetRequiredService<IProfileApiClient>().GetByIdAsync(UserId);
        var thread = provider.GetRequiredService<IThreadsApiClient>().GetByIdAsync(ThreadId);
        await Task.WhenAll(profile, thread).WaitAsync(TimeSpan.FromSeconds(10));
        check((await profile).IsSuccess && (await thread).IsSuccess && boundary.RefreshRequests.Length == 1 &&
              session.SaveCount == 1 && boundary.ProtectedRequests.Count(request => request.Bearer == NewAccess) == 2 &&
              boundary.Requests.All(request => request.Uri.GetLeftPart(UriPartial.Authority) == ContractApi.BaseUrl),
            "Concurrent 401 responses from different typed clients share one refresh and both replay with the rotated token");
    }

    private static async Task CheckWriteReplayAsync(Action<bool, string> check, HttpMethod method)
    {
        var session = new RotatingSession();
        var boundary = new RecordingBoundary((request, _) => Task.FromResult(
            request.Uri.AbsolutePath == RefreshPath ? Json(RenewedSession) :
            request.Bearer == OldAccess ? Problem(HttpStatusCode.Unauthorized) :
            method == HttpMethod.Post
                ? Json(new SettlementResponseDto(OtherId, ThreadId, "PLN", UserId, OtherId, UserId, 12.3456m, DateTimeOffset.UnixEpoch))
                : Json(new ExpenseDetailsResponseDto(OtherId, UserId, ThreadId, "Zażółć & lunch", "PLN", "PLN",
                    12.50m, 12.50m, DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch, [], []))));
        using var provider = Provider(session, boundary);
        var expenses = provider.GetRequiredService<IExpensesApiClient>();
        var success = method == HttpMethod.Post
            ? (await expenses.CreateSettlementAsync(ThreadId, new(UserId, OtherId, UserId, 12.3456m))).IsSuccess
            : (await expenses.UpdateAsync(ThreadId, OtherId, new ExpensePatchRequestDto("Zażółć & lunch",
                [new(UserId, 12.50m)], [new("Bread", 6.25m, 2m, 1, [UserId, OtherId], 0)]))).IsSuccess;
        var attempts = boundary.ProtectedRequests;
        check(success && boundary.RefreshRequests.Length == 1 && attempts.Length == 2 &&
              attempts.All(request => request.Method == method) && attempts[0].Uri == attempts[1].Uri &&
              !string.IsNullOrEmpty(attempts[0].Body) && attempts[0].Body == attempts[1].Body &&
              attempts[0].ContentType == attempts[1].ContentType && attempts[1].Bearer == NewAccess,
            $"Automatic refresh replays {method} exactly once while preserving its URI, JSON body and content type");
    }

    private static async Task CheckFailureBoundariesAsync(Action<bool, string> check)
    {
        var failedSession = new RotatingSession();
        var failedBoundary = new RecordingBoundary((_, _) => Task.FromResult(Problem(HttpStatusCode.Unauthorized)));
        using (var provider = Provider(failedSession, failedBoundary))
        {
            var result = await provider.GetRequiredService<IProfileApiClient>().GetByIdAsync(UserId);
            check(!result.IsSuccess && result.ErrorResponse?.Status == 401 && failedBoundary.RefreshRequests.Length == 1 &&
                  failedBoundary.ProtectedRequests.Length == 1 && failedSession.SaveCount == 0 && failedSession.Stored?.AccessToken == OldAccess,
                "A rejected refresh preserves the session and returns 401 without replaying or refreshing recursively");
        }

        var deniedAgain = new RecordingBoundary((request, _) => Task.FromResult(
            request.Uri.AbsolutePath == RefreshPath ? Json(RenewedSession) : Problem(HttpStatusCode.Unauthorized)));
        using (var provider = Provider(new RotatingSession(), deniedAgain))
        {
            var result = await provider.GetRequiredService<IProfileApiClient>().GetByIdAsync(UserId);
            check(!result.IsSuccess && result.ErrorResponse?.Status == 401 && deniedAgain.RefreshRequests.Length == 1 &&
                  deniedAgain.ProtectedRequests.Length == 2,
                "A retried operation that still returns 401 stops after one refresh and one replay");
        }

        var forbidden = new RecordingBoundary((_, _) => Task.FromResult(Problem(HttpStatusCode.Forbidden)));
        using (var provider = Provider(new RotatingSession(), forbidden))
        {
            var result = await provider.GetRequiredService<IProfileApiClient>().GetByIdAsync(UserId);
            check(!result.IsSuccess && result.ErrorResponse?.Status == 403 && forbidden.RefreshRequests.Length == 0 &&
                  forbidden.ProtectedRequests.Length == 1,
                "Permission failures with HTTP 403 never trigger session refresh or replay");
        }

        var missingRefresh = new RecordingBoundary((_, _) => Task.FromResult(Problem(HttpStatusCode.Unauthorized)));
        using (var provider = Provider(new RotatingSession(hasRefreshToken: false), missingRefresh))
        {
            var result = await provider.GetRequiredService<IProfileApiClient>().GetByIdAsync(UserId);
            check(!result.IsSuccess && missingRefresh.RefreshRequests.Length == 0 && missingRefresh.ProtectedRequests.Length == 1,
                "A session with no refresh token cannot send a refresh request or retry an unauthorized operation");
        }
    }

    private static async Task CheckAuthEndpointsAsync(Action<bool, string> check)
    {
        var boundary = new RecordingBoundary((_, _) => Task.FromResult(Problem(HttpStatusCode.Unauthorized)));
        using var provider = Provider(new RotatingSession(), boundary);
        var auth = provider.GetRequiredService<IAuthApiClient>();
        var login = await auth.LoginAsync(new("test@example.invalid", "fake-password", OtherId));
        check(!login.IsSuccess && boundary.Requests.Count == 1 && boundary.RefreshRequests.Length == 0,
            "Rejected login does not refresh an old session or repeat the login request");
        var refresh = await auth.RefreshSessionAsync(new(OldRefresh));
        check(!refresh.IsSuccess && boundary.Requests.Count == 2 && boundary.RefreshRequests.Length == 1,
            "An explicitly requested refresh that returns 401 does not call itself recursively");

        var logoutBoundary = new RecordingBoundary((request, _) => Task.FromResult(
            request.Uri.AbsolutePath == RefreshPath ? Json(RenewedSession) : request.Bearer == OldAccess
                ? Problem(HttpStatusCode.Unauthorized) : new HttpResponseMessage(HttpStatusCode.NoContent)));
        using var logoutProvider = Provider(new RotatingSession(), logoutBoundary);
        var logout = await logoutProvider.GetRequiredService<IAuthApiClient>().LogoutAsync(new(OtherId));
        check(logout.IsSuccess && logoutBoundary.RefreshRequests.Length == 1 && logoutBoundary.ProtectedRequests.Length == 2 &&
              logoutBoundary.ProtectedRequests.All(request => request.Uri.AbsolutePath == "/api/auth/logout"),
            "The authenticated logout endpoint can refresh once and replay instead of being excluded with public auth endpoints");
    }

    private static async Task CheckCancellationAsync(Action<bool, string> check)
    {
        var refreshStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseRefresh = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var bothStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var expiredRequests = 0;
        var session = new RotatingSession();
        var boundary = new RecordingBoundary(async (request, ct) =>
        {
            if (request.Uri.AbsolutePath == RefreshPath)
            {
                refreshStarted.TrySetResult();
                await releaseRefresh.Task.WaitAsync(ct);
                return Json(RenewedSession);
            }
            if (request.Bearer == OldAccess)
            {
                if (Interlocked.Increment(ref expiredRequests) == 2) bothStarted.TrySetResult();
                await bothStarted.Task.WaitAsync(ct);
                return Problem(HttpStatusCode.Unauthorized);
            }
            return Json(new ThreadDetailsResponseDto(ThreadId, "Still waiting", "PLN", new(1, "GROUP", "Group"),
                DateTimeOffset.UnixEpoch, []));
        });
        using var provider = Provider(session, boundary);
        using var cancellation = new CancellationTokenSource();
        var pending = provider.GetRequiredService<IProfileApiClient>().GetByIdAsync(UserId, cancellation.Token);
        var uncancelled = provider.GetRequiredService<IThreadsApiClient>().GetByIdAsync(ThreadId);
        await refreshStarted.Task.WaitAsync(TimeSpan.FromSeconds(10));
        cancellation.Cancel();
        var cancelled = false;
        try { await pending.WaitAsync(TimeSpan.FromSeconds(10)); }
        catch (OperationCanceledException) { cancelled = true; }
        check(cancelled && boundary.ProtectedRequests.Count(request => request.Uri.AbsolutePath == $"/api/profiles/{UserId}") == 1,
            "Cancellation during session refresh propagates without replaying the cancelled operation");
        releaseRefresh.TrySetResult();
        var result = await uncancelled.WaitAsync(TimeSpan.FromSeconds(10));
        check(result.IsSuccess && boundary.RefreshRequests.Length == 1 && session.SaveCount == 1 &&
              boundary.ProtectedRequests.Count(request => request.Bearer == NewAccess) == 1,
            "Cancelling one waiter does not cancel the shared refresh or the other client's successful replay");
    }

    private static async Task CheckSessionReplacementAsync(Action<bool, string> check)
    {
        foreach (var signOut in new[] { true, false })
        {
            var session = new RotatingSession();
            var refreshStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var releaseRefresh = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var boundary = new RecordingBoundary(async (request, ct) =>
            {
                if (request.Uri.AbsolutePath != RefreshPath)
                    return request.Bearer == OldAccess ? Problem(HttpStatusCode.Unauthorized) : Profile();
                refreshStarted.TrySetResult();
                await releaseRefresh.Task.WaitAsync(ct);
                return Json(RenewedSession);
            });
            using var provider = Provider(session, boundary);
            var pending = provider.GetRequiredService<IProfileApiClient>().GetByIdAsync(UserId);
            await refreshStarted.Task.WaitAsync(TimeSpan.FromSeconds(10));
            var replacement = signOut ? null : RenewedSession with
            {
                AccessToken = "fake-other-account-access", RefreshToken = "fake-other-account-refresh", SessionId = Guid.NewGuid()
            };
            session.ReplaceSession(replacement, signOut ? null : OtherId);
            releaseRefresh.TrySetResult();
            var result = await pending.WaitAsync(TimeSpan.FromSeconds(10));
            check(!result.IsSuccess && boundary.ProtectedRequests.Length == 1 && session.SaveCount == 0 && session.Stored == replacement,
                signOut
                    ? "Logging out during refresh cannot restore the old session or replay its operation"
                    : "Changing account during refresh cannot overwrite the new session or replay the previous account's operation");
        }
    }

    private static ServiceProvider Provider(RotatingSession session, RecordingBoundary boundary)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ISecureStorageService>(session);
        services.AddApiClients($"{ContractApi.BaseUrl}/api");
        services.ConfigureHttpClientDefaults(builder => builder.ConfigurePrimaryHttpMessageHandler(() => boundary));
        return services.BuildServiceProvider();
    }

    private static HttpResponseMessage Profile() => Json(new { UserId, Username = "Renewed profile" });
    private static HttpResponseMessage Json(object body) => new(HttpStatusCode.OK)
    {
        Content = new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json")
    };
    private static HttpResponseMessage Problem(HttpStatusCode status) => new(status)
    {
        Content = new StringContent($"{{\"status\":{(int)status},\"detail\":\"Test authentication failure\"}}", Encoding.UTF8, "application/problem+json")
    };

    private sealed record CapturedRequest(HttpMethod Method, Uri Uri, string? Bearer, string? Body, string? ContentType);

    private sealed class RecordingBoundary(Func<CapturedRequest, CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        public ConcurrentQueue<CapturedRequest> Requests { get; } = new();
        public CapturedRequest[] RefreshRequests => Requests.Where(request => request.Uri.AbsolutePath == RefreshPath).ToArray();
        public CapturedRequest[] ProtectedRequests => Requests.Where(request => request.Uri.AbsolutePath != RefreshPath).ToArray();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var captured = new CapturedRequest(request.Method, request.RequestUri!, request.Headers.Authorization?.Parameter,
                request.Content is null ? null : await request.Content.ReadAsStringAsync(ct), request.Content?.Headers.ContentType?.ToString());
            Requests.Enqueue(captured);
            return await respond(captured, ct);
        }
    }

    private sealed class RotatingSession(bool hasRefreshToken = true) : ISecureStorageService
    {
        private AuthResponse? _session = new(OldAccess, hasRefreshToken ? OldRefresh : string.Empty,
            DateTimeOffset.UtcNow.AddMinutes(-5), DateTimeOffset.UtcNow.AddDays(1), Guid.NewGuid());
        private int _saveCount;
        private Guid? _userId = UserId;
        public AuthResponse? Stored => Volatile.Read(ref _session);
        public int SaveCount => Volatile.Read(ref _saveCount);
        public Task<string?> GetAccessTokenAsync() => Task.FromResult(Stored?.AccessToken);
        public Task<string?> GetRefreshTokenAsync() => Task.FromResult(Stored?.RefreshToken);
        public Task<DateTimeOffset?> GetAccessTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(Stored?.AccessTokenExpiresAt);
        public Task<DateTimeOffset?> GetRefreshTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(Stored?.RefreshTokenExpiresAt);
        public Task<Guid?> GetSessionIdAsync() => Task.FromResult<Guid?>(Stored?.SessionId);
        public Task SaveAuthSessionAsync(AuthResponse response)
        {
            Interlocked.Exchange(ref _session, response);
            Interlocked.Increment(ref _saveCount);
            return Task.CompletedTask;
        }
        public void ReplaceSession(AuthResponse? session, Guid? userId)
        {
            _userId = userId;
            Interlocked.Exchange(ref _session, session);
        }
        public Task ClearAuthSessionAsync() { ReplaceSession(null, null); return Task.CompletedTask; }
        public Task<Guid?> GetUserIdAsync() => Task.FromResult(_userId);
        public Task<Guid> GetOrCreateDeviceId() => Task.FromResult(OtherId);
        public Task<Guid?> GetDeviceId() => Task.FromResult<Guid?>(OtherId);
    }
}
