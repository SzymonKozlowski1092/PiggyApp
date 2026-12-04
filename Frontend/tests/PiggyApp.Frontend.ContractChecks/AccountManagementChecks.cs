using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Commands.ChangeEmail;
using PiggyApp.Frontend.Application.Auth.Commands.ChangePassword;
using PiggyApp.Frontend.Application.Auth.Commands.Logout;
using PiggyApp.Frontend.Application.Auth.Commands.ResetPassword;
using PiggyApp.Frontend.Application.Auth.Commands.SendPasswordReset;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Application.UserProfile.Persons.Commands.ChangePerson;
using PiggyApp.Frontend.Application.UserProfile.Profile.Commands.ChangeUsername;
using PiggyApp.Frontend.Infrastructure.Extensions;

internal static class AccountManagementChecks
{
    private const string AccessToken = "test-account-access";
    private const string RefreshToken = "test-account-refresh";
    private const string RenewedAccessToken = "test-renewed-access";
    private const string LogoutPath = "/api/auth/logout-all-devices";
    private const string ChangePasswordPath = "/api/users/change-password";
    private const string SendResetPath = "/api/auth/reset-password/send";
    private const string ConfirmResetPath = "/api/auth/reset-password/confirm";
    private const string PersonPath = "/api/persons";
    private const string UsernamePath = "/api/profiles/username";
    private const string RefreshPath = "/api/auth/refresh-session";
    private const string Email = "account@example.test";
    private const string OldPassword = "OldExample123";
    private const string NewPassword = "NewExample123";
    private static readonly Guid UserId = Guid.Parse("b9825af3-38a3-4f20-a2a5-75ced9a8d519");
    private static readonly AuthResponse InitialSession = new(AccessToken, RefreshToken,
        DateTimeOffset.UtcNow.AddMinutes(15), DateTimeOffset.UtcNow.AddDays(1), Guid.NewGuid());

    public static async Task<int> RunAsync()
    {
        var passed = 0;
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException(name);
            Console.WriteLine($"PASS {name}");
            passed++;
        }

        await CheckLogoutAsync(Check);
        await CheckChangePasswordAsync(Check);
        await CheckResetPasswordAsync(Check);
        await CheckChangeEmailAsync(Check);
        await CheckChangePersonAsync(Check);
        await CheckChangeUsernameAsync(Check);
        return passed;
    }

    private static async Task CheckLogoutAsync(Action<bool, string> check)
    {
        using var fixture = new Fixture();
        fixture.Boundary.Respond = _ => throw new HttpRequestException("Simulated network failure");
        var failed = await fixture.Mediator.Send(new LogoutCommand(true));
        check(!failed.IsSuccess && failed.Error?.Code == 0 &&
              !string.IsNullOrWhiteSpace(failed.Error.Message) && fixture.Storage.Session == InitialSession,
            "A network failure during logout-all leaves the local session available for retry");

        var renewedSession = InitialSession with { AccessToken = RenewedAccessToken, RefreshToken = "test-renewed-refresh" };
        fixture.Boundary.Requests.Clear();
        fixture.Boundary.Respond = request => request.Path == RefreshPath
            ? Json(HttpStatusCode.OK, renewedSession)
            : request.Bearer == RenewedAccessToken ? NoContent() : Problem(HttpStatusCode.Unauthorized);

        var success = await fixture.Mediator.Send(new LogoutCommand(true));
        var requests = fixture.Boundary.Requests;
        check(success.IsSuccess && requests.Count == 3 &&
              requests[0] == new CapturedRequest(HttpMethod.Post, LogoutPath, AccessToken, null) &&
              requests[1] is { Path: RefreshPath, Bearer: null } &&
              requests[2] == new CapturedRequest(HttpMethod.Post, LogoutPath, RenewedAccessToken, null),
            "Logout-all uses a bodyless authenticated POST and retries once after token refresh");
        check(fixture.Storage.Session is null && fixture.Storage.ClearCount == 1,
            "Successful logout-all clears the entire local authentication session");
    }

    private static async Task CheckChangePasswordAsync(Action<bool, string> check)
    {
        using var fixture = new Fixture();
        fixture.Boundary.Respond = _ => Problem(HttpStatusCode.Forbidden, "Wrong password");
        var command = new ChangePasswordCommand(OldPassword, NewPassword, NewPassword);
        var denied = await fixture.Mediator.Send(command);
        check(!denied.IsSuccess && denied.Error?.Code == 403 &&
              denied.Error.Message.Contains("obecne hasło", StringComparison.OrdinalIgnoreCase) &&
              fixture.Boundary.Requests.Count == 1 && fixture.Storage.Session == InitialSession,
            "A wrong current password remains a 403 and keeps the existing local session");

        var request = fixture.Boundary.Requests.Single();
        using var body = JsonDocument.Parse(request.Body!);
        check(request is { Path: ChangePasswordPath, Bearer: AccessToken } && request.Method == HttpMethod.Post &&
              body.RootElement.EnumerateObject().Count() == 3 &&
              body.RootElement.GetProperty("oldPassword").GetString() == OldPassword &&
              body.RootElement.GetProperty("newPassword").GetString() == NewPassword &&
              body.RootElement.GetProperty("repeatNewPassword").GetString() == NewPassword,
            "Change password sends the three password fields required by the authenticated endpoint");

        fixture.Boundary.Respond = _ => NoContent();
        var success = await fixture.Mediator.Send(command);
        check(success.IsSuccess && fixture.Storage.Session is null && fixture.Storage.ClearCount == 1,
            "Successful change password clears the local session after backend revocation");
    }

    private static async Task CheckResetPasswordAsync(Action<bool, string> check)
    {
        using var fixture = new Fixture();
        var sent = await fixture.Mediator.Send(new SendPasswordResetCommand(Email));
        var send = fixture.Boundary.Requests.Single();
        using var sendBody = JsonDocument.Parse(send.Body!);
        check(sent.IsSuccess && send is { Path: SendResetPath, Bearer: null } && send.Method == HttpMethod.Post &&
              sendBody.RootElement.EnumerateObject().Count() == 1 &&
              sendBody.RootElement.GetProperty("email").GetString() == Email,
            "Sending a password reset uses an anonymous POST containing only the email address");

        const string code = "012345";
        const string invalidCode = "The password reset code is invalid or expired.";
        var command = new ResetPasswordCommand(Email, code, NewPassword, NewPassword);
        fixture.Boundary.Respond = _ => Problem(HttpStatusCode.BadRequest, invalidCode);
        var failed = await fixture.Mediator.Send(command);
        var confirm = fixture.Boundary.Requests[1];
        using var confirmBody = JsonDocument.Parse(confirm.Body!);
        check(!failed.IsSuccess && failed.Error?.Code == 400 &&
              failed.Error.Message.Contains("kod", StringComparison.OrdinalIgnoreCase) &&
              failed.Error.Message.Contains("wygasł", StringComparison.OrdinalIgnoreCase) &&
              confirm is { Path: ConfirmResetPath, Bearer: null } && confirm.Method == HttpMethod.Post &&
              confirmBody.RootElement.EnumerateObject().Count() == 4 &&
              confirmBody.RootElement.GetProperty("email").GetString() == Email &&
              confirmBody.RootElement.GetProperty("code").GetString() == code &&
              confirmBody.RootElement.GetProperty("newPassword").GetString() == NewPassword &&
              confirmBody.RootElement.GetProperty("repeatNewPassword").GetString() == NewPassword,
            "An anonymous reset confirmation preserves the six-digit code and surfaces an invalid-code 400");

        fixture.Boundary.Respond = _ => Problem(HttpStatusCode.Unauthorized);
        var unauthorized = await fixture.Mediator.Send(command);
        check(!unauthorized.IsSuccess && unauthorized.Error?.Code == 401 && fixture.Boundary.Requests.Count == 3,
            "A 401 from anonymous reset confirmation never starts a session refresh");

        fixture.Boundary.Respond = _ => NoContent();
        var success = await fixture.Mediator.Send(command);
        check(success.IsSuccess && fixture.Storage.Session == InitialSession && fixture.Storage.ClearCount == 0,
            "Reset confirmation accepts an empty 204 without creating or changing any local session");
    }

    private static async Task CheckChangeEmailAsync(Action<bool, string> check)
    {
        using var fixture = new Fixture();
        const string newEmail = "new@example.test";
        const string code = "012345";

        var sent = await fixture.Mediator.Send(new SendChangeEmailCommand(newEmail));
        var confirmed = await fixture.Mediator.Send(new ConfirmChangeEmailCommand(code));

        var send = fixture.Boundary.Requests[0];
        var confirm = fixture.Boundary.Requests[1];
        using var sendBody = JsonDocument.Parse(send.Body!);
        using var confirmBody = JsonDocument.Parse(confirm.Body!);
        check(sent.IsSuccess && confirmed.IsSuccess && fixture.Boundary.Requests.Count == 2 &&
              send is { Path: "/api/users/change-email/send", Bearer: AccessToken } && send.Method == HttpMethod.Post &&
              sendBody.RootElement.EnumerateObject().Count() == 1 &&
              sendBody.RootElement.GetProperty("newEmail").GetString() == newEmail &&
              confirm is { Path: "/api/users/change-email/confirm", Bearer: AccessToken } && confirm.Method == HttpMethod.Post &&
              confirmBody.RootElement.EnumerateObject().Count() == 1 &&
              confirmBody.RootElement.GetProperty("code").GetString() == code,
            "Email change sends authenticated requests with the new address, then the code including its leading zero");
        check(fixture.Storage.Session == InitialSession && fixture.Storage.ClearCount == 0,
            "Successful email change preserves the current session");
    }

    private static async Task CheckChangePersonAsync(Action<bool, string> check)
    {
        using var fixture = new Fixture();
        var dateOfBirth = new DateOnly(1992, 4, 7);
        fixture.Boundary.Respond = _ => Json(HttpStatusCode.OK, new
        {
            userId = UserId,
            firstName = "Łukasz",
            lastName = "Nowak",
            dateOfBirth
        });
        var result = await fixture.Mediator.Send(new ChangePersonCommand("Łukasz", null, dateOfBirth));
        var request = fixture.Boundary.Requests.Single();
        using var body = JsonDocument.Parse(request.Body!);
        check(result.IsSuccess && result.Value is { FirstName: "Łukasz", LastName: "Nowak" } &&
              result.Value.UserId == UserId && result.Value.DateOfBirth == dateOfBirth &&
              request is { Path: PersonPath, Bearer: AccessToken } && request.Method == HttpMethod.Patch &&
              body.RootElement.EnumerateObject().Count() == 2 &&
              body.RootElement.GetProperty("firstName").GetString() == "Łukasz" &&
              body.RootElement.GetProperty("dateOfBirth").GetString() == "1992-04-07",
            "Personal-data PATCH omits unchanged fields, sends an ISO date and returns the saved person");

        fixture.Boundary.Respond = _ => Problem(HttpStatusCode.UnprocessableEntity, "Invalid full name.");
        var invalid = await fixture.Mediator.Send(new ChangePersonCommand("Łukasz1", null, null));
        check(!invalid.IsSuccess && invalid.Error?.Code == 422 && invalid.Value is null,
            "A personal-data rejection does not return a saved person");
    }

    private static async Task CheckChangeUsernameAsync(Action<bool, string> check)
    {
        using var fixture = new Fixture();
        fixture.Boundary.Respond = _ => Json(HttpStatusCode.OK, new { userId = UserId, username = "SavedUsername" });
        var result = await fixture.Mediator.Send(new ChangeUsernameCommand("SavedUsername"));
        var request = fixture.Boundary.Requests.Single();
        using var body = JsonDocument.Parse(request.Body!);
        check(result.IsSuccess && result.Value is { Username: "SavedUsername", AvatarUrl: null } &&
              result.Value.UserId == UserId && request is { Path: UsernamePath, Bearer: AccessToken } &&
              request.Method == HttpMethod.Put && body.RootElement.EnumerateObject().Count() == 1 &&
              body.RootElement.GetProperty("username").GetString() == "SavedUsername",
            "Username change uses the authenticated PUT contract and accepts a profile without avatar");

        fixture.Boundary.Respond = _ => Problem(HttpStatusCode.Conflict, "Username is already taken.");
        var conflict = await fixture.Mediator.Send(new ChangeUsernameCommand("TakenUsername"));
        check(!conflict.IsSuccess && conflict.Error?.Code == 409 && conflict.Value is null &&
              conflict.Error.Message.Contains("zajęta", StringComparison.OrdinalIgnoreCase),
            "A server-supplied username conflict reaches the application without a saved profile");

        fixture.Boundary.Requests.Clear();
        fixture.Boundary.Respond = _ => Problem(HttpStatusCode.Unauthorized);
        var unauthorized = await fixture.Mediator.Send(new ChangeUsernameCommand("SavedUsername"));
        check(!unauthorized.IsSuccess && unauthorized.Error?.Code == 401 &&
              fixture.Boundary.Requests.Count == 2 && fixture.Boundary.Requests[1].Path == RefreshPath &&
              fixture.Storage.Session == InitialSession,
            "A rejected refresh returns the protected account operation's 401 without replaying the PUT");
    }

    internal static HttpResponseMessage NoContent() => new(HttpStatusCode.NoContent);

    internal static HttpResponseMessage Problem(HttpStatusCode status, string detail = "Synthetic account error") =>
        Json(status, new { status = (int)status, detail });

    internal static HttpResponseMessage Json(HttpStatusCode status, object payload) => new(status)
    {
        Content = JsonContent.Create(payload)
    };

    internal sealed class Fixture : IDisposable
    {
        private readonly ServiceProvider _provider;
        public RecordingBoundary Boundary { get; } = new();
        public TestAccountSession Storage { get; } = new();
        public IMediator Mediator => _provider.GetRequiredService<IMediator>();

        public Fixture()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<ISecureStorageService>(Storage);
            services.AddApiClients(ContractApi.BaseUrl);
            services.AddApplication();
            services.ConfigureHttpClientDefaults(builder => builder.ConfigurePrimaryHttpMessageHandler(() => Boundary));
            _provider = services.BuildServiceProvider();
        }

        public void Dispose() => _provider.Dispose();
    }

    internal sealed record CapturedRequest(HttpMethod Method, string Path, string? Bearer, string? Body);

    internal sealed class RecordingBoundary : HttpMessageHandler
    {
        public List<CapturedRequest> Requests { get; } = [];
        public Func<CapturedRequest, HttpResponseMessage> Respond { get; set; } = _ => NoContent();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var captured = new CapturedRequest(request.Method, request.RequestUri!.AbsolutePath,
                request.Headers.Authorization?.Parameter,
                request.Content is null ? null : await request.Content.ReadAsStringAsync(ct));
            Requests.Add(captured);
            return Respond(captured);
        }
    }

    internal sealed class TestAccountSession : ISecureStorageService
    {
        public AuthResponse? Session { get; private set; } = InitialSession;
        public int ClearCount { get; private set; }
        public Task<string?> GetAccessTokenAsync() => Task.FromResult(Session?.AccessToken);
        public Task<string?> GetRefreshTokenAsync() => Task.FromResult(Session?.RefreshToken);
        public Task<DateTimeOffset?> GetAccessTokenExpiresAtAsync() => Task.FromResult(Session?.AccessTokenExpiresAt);
        public Task<DateTimeOffset?> GetRefreshTokenExpiresAtAsync() => Task.FromResult(Session?.RefreshTokenExpiresAt);
        public Task<Guid?> GetSessionIdAsync() => Task.FromResult(Session?.SessionId);
        public Task<Guid?> GetUserIdAsync() => Task.FromResult<Guid?>(Session is null ? null : UserId);
        public Task<Guid> GetOrCreateDeviceId() => Task.FromResult(Guid.NewGuid());
        public Task<Guid?> GetDeviceId() => Task.FromResult<Guid?>(null);

        public Task SaveAuthSessionAsync(AuthResponse response)
        {
            Session = response;
            return Task.CompletedTask;
        }

        public Task ClearAuthSessionAsync()
        {
            Session = null;
            ClearCount++;
            return Task.CompletedTask;
        }
    }
}
