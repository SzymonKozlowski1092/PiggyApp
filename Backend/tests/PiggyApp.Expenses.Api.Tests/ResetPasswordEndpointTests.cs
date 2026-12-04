using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PiggyApp.Identity.Application.Abstractions.Email;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Infrastructure.Persistence;
using Xunit;
using static PiggyApp.Expenses.Api.Tests.IdentityEndpointTestHost;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class ResetPasswordEndpointTests
{
    private const string Email = "reset-password@example.test";
    private const string OtherEmail = "unknown-password-reset@example.test";
    private const string OldPassword = "Current-Test-Password1";
    private const string NewPassword = "Updated-Test-Password2";
    private const string SendPath = "/api/auth/reset-password/send";
    private const string ConfirmPath = "/api/auth/reset-password/confirm";

    [Fact]
    public async Task ResetPassword_SetsNewCredentials_RevokesSessions_AndConsumesCode()
    {
        var sender = new RecordingEmailSender();
        await using var app = await StartHostAsync(sender);
        using var client = CreateClient(app);
        using var originalLogin = await LoginAsync(client, OldPassword);
        Assert.Equal(HttpStatusCode.OK, originalLogin.StatusCode);
        var originalSession = await originalLogin.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(originalSession);

        var code = await SendCodeAsync(client, sender);
        using var reset = await ConfirmAsync(client, code);
        using var replay = await ConfirmAsync(client, code);
        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, replay.StatusCode);

        using var revokedRefresh = await client.PostAsJsonAsync(
            "/api/auth/refresh-session", new { originalSession.RefreshToken });
        using var oldLogin = await LoginAsync(client, OldPassword);
        using var newLogin = await LoginAsync(client, NewPassword);
        Assert.Equal(HttpStatusCode.Unauthorized, revokedRefresh.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);
    }

    [Fact]
    public async Task SendResetPassword_HidesAccountExistence_AndDoesNotResendDuringCooldown()
    {
        var sender = new RecordingEmailSender();
        await using var app = await StartHostAsync(sender);
        using var client = CreateClient(app);

        using var unknown = await SendAsync(client, OtherEmail);
        Assert.Equal(HttpStatusCode.NoContent, unknown.StatusCode);
        Assert.Empty(sender.Messages);

        using var known = await SendAsync(client, Email);
        using var repeated = await SendAsync(client, Email);
        Assert.Equal(unknown.StatusCode, known.StatusCode);
        Assert.Equal(unknown.StatusCode, repeated.StatusCode);
        Assert.Equal(await unknown.Content.ReadAsStringAsync(), await known.Content.ReadAsStringAsync());
        Assert.Equal(Email, Assert.Single(sender.Messages).To);
    }

    [Fact]
    public async Task SendResetPassword_AllowsImmediateRetryAfterEmailDeliveryFails()
    {
        var sender = new RecordingEmailSender(failFirstSend: true);
        await using var app = await StartHostAsync(sender);
        using var client = CreateClient(app);

        using var failedDelivery = await SendAsync(client, Email);
        Assert.Equal(HttpStatusCode.NoContent, failedDelivery.StatusCode);
        Assert.Empty(sender.Messages);

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            Assert.False(await dbContext.VerificationCodes.AnyAsync());
        }

        var code = await SendCodeAsync(client, sender);
        using var reset = await ConfirmAsync(client, code);
        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_InvalidatesAnOutstandingResetCode()
    {
        var sender = new RecordingEmailSender();
        await using var app = await StartHostAsync(sender);
        using var client = CreateClient(app);
        using var login = await LoginAsync(client, OldPassword);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var session = await login.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(session);

        var code = await SendCodeAsync(client, sender);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        using var change = await client.PostAsJsonAsync("/api/users/change-password", new
        {
            oldPassword = OldPassword,
            newPassword = NewPassword,
            repeatNewPassword = NewPassword
        });
        Assert.Equal(HttpStatusCode.NoContent, change.StatusCode);

        client.DefaultRequestHeaders.Authorization = null;
        using var staleReset = await ConfirmAsync(client, code);
        Assert.Equal(HttpStatusCode.BadRequest, staleReset.StatusCode);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("   ", "   ")]
    [InlineData(NewPassword, "Different-Test-Password3")]
    public async Task ConfirmResetPassword_RejectsInvalidPasswords_WithoutConsumingTheCode(
        string newPassword, string repeatNewPassword)
    {
        var sender = new RecordingEmailSender();
        await using var app = await StartHostAsync(sender);
        using var client = CreateClient(app);
        var code = await SendCodeAsync(client, sender);

        using var invalid = await ConfirmAsync(client, code, newPassword, repeatNewPassword);
        using var correct = await ConfirmAsync(client, code);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, correct.StatusCode);
    }

    [Fact]
    public async Task ConfirmResetPassword_RejectsAnExhaustedCode_EvenIfTheCorrectCodeIsThenProvided()
    {
        var sender = new RecordingEmailSender();
        await using var app = await StartHostAsync(sender);
        using var client = CreateClient(app);
        var code = await SendCodeAsync(client, sender);
        var wrongCode = code == "123456" ? "654321" : "123456";

        for (var attempt = 0; attempt < 3; attempt++)
        {
            using var invalid = await ConfirmAsync(client, wrongCode);
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        }

        using var exhausted = await ConfirmAsync(client, code);
        using var originalLogin = await LoginAsync(client, OldPassword);
        Assert.Equal(HttpStatusCode.BadRequest, exhausted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, originalLogin.StatusCode);
    }

    [Fact]
    public async Task ConfirmResetPassword_RejectsExpiredCodes()
    {
        var sender = new RecordingEmailSender();
        await using var app = await StartHostAsync(sender);
        using var client = CreateClient(app);
        var code = await SendCodeAsync(client, sender);

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            var issuedCode = await dbContext.VerificationCodes.SingleAsync();
            issuedCode.ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(-1);
            await dbContext.SaveChangesAsync();
        }

        using var expired = await ConfirmAsync(client, code);
        Assert.Equal(HttpStatusCode.BadRequest, expired.StatusCode);
    }

    [Fact]
    public async Task ConfirmResetPassword_RejectsEmailVerificationCodes()
    {
        const string emailVerificationCode = "123456";
        var sender = new RecordingEmailSender();
        await using var app = await StartHostAsync(sender);
        using var client = CreateClient(app);

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            var codeService = scope.ServiceProvider.GetRequiredService<IVerificationCodeService>();
            var userId = await dbContext.Users.Select(user => user.Id).SingleAsync();
            var typeId = await dbContext.VerificationCodeTypes.Where(type => type.Name == "EmailConfirmation")
                .Select(type => type.Id).SingleAsync();
            dbContext.VerificationCodes.Add(new VerificationCode
            {
                UserId = userId,
                TypeId = typeId,
                CodeHash = codeService.HashCode(userId, emailVerificationCode),
                CreatedAt = DateTimeOffset.UtcNow,
                ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(10)
            });
            await dbContext.SaveChangesAsync();
        }

        using var wrongPurpose = await ConfirmAsync(client, emailVerificationCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrongPurpose.StatusCode);
    }

    private static Task<WebApplication> StartHostAsync(RecordingEmailSender sender) =>
        StartAsync(new User
        {
            Id = Guid.NewGuid(),
            Email = Email,
            EmailVerifiedAt = DateTimeOffset.UtcNow,
            Status = AccountStatus.Active
        }, OldPassword, configureServices: services =>
            services.Replace(ServiceDescriptor.Singleton<IEmailSender>(sender)));

    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string password) =>
        client.PostAsJsonAsync("/api/auth/login", new { email = Email, password, deviceId = Guid.NewGuid() });

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, string email) =>
        client.PostAsJsonAsync(SendPath, new { email });

    private static async Task<string> SendCodeAsync(HttpClient client, RecordingEmailSender sender)
    {
        using var response = await SendAsync(client, Email);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var message = Assert.Single(sender.Messages);
        Assert.Equal(Email, message.To);
        var code = Regex.Match(message.TextBody, @"\b[0-9]{6}\b");
        Assert.True(code.Success);
        return code.Value;
    }

    private static Task<HttpResponseMessage> ConfirmAsync(
        HttpClient client, string code, string newPassword = NewPassword, string repeatNewPassword = NewPassword) =>
        client.PostAsJsonAsync(ConfirmPath, new { email = Email, code, newPassword, repeatNewPassword });

    private sealed class RecordingEmailSender(bool failFirstSend = false) : IEmailSender
    {
        private readonly ConcurrentQueue<EmailMessage> _messages = new();
        private int _failNextSend = failFirstSend ? 1 : 0;

        public IEnumerable<EmailMessage> Messages => _messages;

        public Task SendAsync(EmailMessage message, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (Interlocked.Exchange(ref _failNextSend, 0) != 0)
                throw new SmtpException("Test email delivery failed.");

            _messages.Enqueue(message);
            return Task.CompletedTask;
        }
    }
}
