using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Infrastructure.Persistence;
using Xunit;
using static PiggyApp.Expenses.Api.Tests.IdentityEndpointTestHost;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class ChangePasswordEndpointTests
{
    private const string Email = "change-password@example.test";
    private const string OldPassword = "Current-Test-Password1";
    private const string NewPassword = "Updated-Test-Password2";
    private const string ChangePasswordPath = "/api/users/change-password";

    [Fact]
    public async Task ChangePassword_UpdatesCredentialsAndRevokesExistingRefreshSessions()
    {
        var user = CreateUser();
        await using var app = await StartHostAsync(user);
        using var client = CreateClient(app);
        var currentDevice = await SignInAsync(client, OldPassword);
        var otherDevice = await SignInAsync(client, OldPassword);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", currentDevice.AccessToken);
        using var change = await ChangePasswordAsync(client, OldPassword, NewPassword, NewPassword);
        Assert.Equal(HttpStatusCode.NoContent, change.StatusCode);

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            var sessions = await dbContext.Sessions.Where(session => session.UserId == user.Id).ToListAsync();
            Assert.Equal(2, sessions.Count);
            Assert.All(sessions, session => Assert.NotNull(session.RevokedAt));
        }

        client.DefaultRequestHeaders.Authorization = null;
        using var oldLogin = await LoginAsync(client, OldPassword);
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);
        var newSession = await SignInAsync(client, NewPassword);

        using var currentDeviceRefresh = await RefreshAsync(client, currentDevice.RefreshToken);
        using var otherDeviceRefresh = await RefreshAsync(client, otherDevice.RefreshToken);
        using var newSessionRefresh = await RefreshAsync(client, newSession.RefreshToken);
        Assert.Equal(HttpStatusCode.Unauthorized, currentDeviceRefresh.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, otherDeviceRefresh.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newSessionRefresh.StatusCode);
    }

    [Theory]
    [InlineData(OldPassword, "", "", HttpStatusCode.BadRequest)]
    [InlineData(OldPassword, "   ", "   ", HttpStatusCode.BadRequest)]
    [InlineData(OldPassword, NewPassword, "different", HttpStatusCode.BadRequest)]
    [InlineData("wrong-current-password", NewPassword, NewPassword, HttpStatusCode.Forbidden)]
    public async Task ChangePassword_RejectedRequestPreservesCredentialsAndRefreshSession(
        string oldPassword, string newPassword, string repeatNewPassword, HttpStatusCode expectedStatus)
    {
        var user = CreateUser();
        await using var app = await StartHostAsync(user);
        using var client = CreateClient(app);
        var session = await SignInAsync(client, OldPassword);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);

        using var change = await ChangePasswordAsync(client, oldPassword, newPassword, repeatNewPassword);
        Assert.Equal(expectedStatus, change.StatusCode);

        client.DefaultRequestHeaders.Authorization = null;
        using var unchangedLogin = await LoginAsync(client, OldPassword);
        using var unchangedSession = await RefreshAsync(client, session.RefreshToken);
        Assert.Equal(HttpStatusCode.OK, unchangedLogin.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unchangedSession.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_SerializesRequestsUsingTheSameCurrentPassword()
    {
        const string otherPassword = "Another-Test-Password3";
        var credentialsLock = new TestCredentialsLock();
        var save = new PausePasswordChangeSave();
        await using var app = await StartHostAsync(CreateUser(), save, credentialsLock);
        using var client = CreateClient(app);
        var session = await SignInAsync(client, OldPassword);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);

        var firstChange = ChangePasswordAsync(client, OldPassword, NewPassword, NewPassword);
        await save.WaitUntilSavingAsync();
        var secondChange = ChangePasswordAsync(client, OldPassword, otherPassword, otherPassword);
        try
        {
            await credentialsLock.WaitUntilQueuedAsync();
        }
        finally
        {
            save.Continue();
        }

        using var firstResponse = await firstChange;
        using var secondResponse = await secondChange;
        Assert.Equal(HttpStatusCode.NoContent, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);

        client.DefaultRequestHeaders.Authorization = null;
        await SignInAsync(client, NewPassword);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChangePassword_RejectsRequestsUsingPreviousCredentialsAfterWaiting(bool refreshSession)
    {
        var credentialsLock = new TestCredentialsLock();
        var save = new PausePasswordChangeSave();
        await using var app = await StartHostAsync(CreateUser(), save, credentialsLock);
        using var client = CreateClient(app);
        var session = await SignInAsync(client, OldPassword);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);

        var change = ChangePasswordAsync(client, OldPassword, NewPassword, NewPassword);
        await save.WaitUntilSavingAsync();
        var authentication = refreshSession
            ? RefreshAsync(client, session.RefreshToken)
            : LoginAsync(client, OldPassword);
        try
        {
            await credentialsLock.WaitUntilQueuedAsync();
        }
        finally
        {
            save.Continue();
        }

        using var changeResponse = await change;
        using var authenticationResponse = await authentication;
        Assert.Equal(HttpStatusCode.NoContent, changeResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, authenticationResponse.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_RequiresAuthentication()
    {
        await using var app = await StartHostAsync(CreateUser());
        using var client = CreateClient(app);

        using var change = await ChangePasswordAsync(client, OldPassword, NewPassword, NewPassword);
        Assert.Equal(HttpStatusCode.Unauthorized, change.StatusCode);
    }

    private static User CreateUser() => new()
    {
        Id = Guid.NewGuid(),
        Email = Email,
        Status = AccountStatus.Active
    };

    private static Task<WebApplication> StartHostAsync(
        User user, IInterceptor? interceptor = null, TestCredentialsLock? credentialsLock = null) =>
        StartAsync(user, OldPassword, interceptor, credentialsLock);

    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string password) =>
        client.PostAsJsonAsync("/api/auth/login", new { email = Email, password, deviceId = Guid.NewGuid() });

    private static Task<HttpResponseMessage> ChangePasswordAsync(
        HttpClient client, string oldPassword, string newPassword, string repeatNewPassword) =>
        client.PostAsJsonAsync(ChangePasswordPath, new { oldPassword, newPassword, repeatNewPassword });

    private static async Task<AuthResponseDto> SignInAsync(HttpClient client, string password)
    {
        using var response = await LoginAsync(client, password);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var credentials = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(credentials);
        return credentials;
    }

    private static Task<HttpResponseMessage> RefreshAsync(HttpClient client, string refreshToken) =>
        client.PostAsJsonAsync("/api/auth/refresh-session", new { refreshToken });

    private sealed class PausePasswordChangeSave : SaveChangesInterceptor
    {
        private readonly TaskCompletionSource _saving = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource _continue = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task WaitUntilSavingAsync() => _saving.Task.WaitAsync(TimeSpan.FromSeconds(10));

        public void Continue() => _continue.TrySetResult();

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (eventData.Context!.ChangeTracker.Entries<User>()
                .Any(entry => entry.State == EntityState.Modified && entry.Property(user => user.PasswordHash).IsModified))
            {
                _saving.TrySetResult();
                await _continue.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);
            }

            return result;
        }
    }
}
