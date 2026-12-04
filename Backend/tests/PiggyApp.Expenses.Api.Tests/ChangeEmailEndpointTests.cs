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

public sealed class ChangeEmailEndpointTests
{
    private const string Email = "change-email@example.test";
    private const string NewEmail = "new-change-email@example.test";
    private const string OtherEmail = "other-change-email@example.test";
    private const string Password = "Current-Test-Password1";
    private const string SendPath = "/api/users/change-email/send";
    private const string ConfirmPath = "/api/users/change-email/confirm";

    [Fact]
    public async Task ChangeEmail_UpdatesVerifiedAddressOnlyAfterConfirmation()
    {
        var sender = new RecordingEmailSender();
        var user = CreateUser(Email);
        await using var app = await StartHostAsync(user, sender);
        using var client = CreateClient(app);
        await AuthenticateAsync(client, Email);

        var code = await SendCodeAsync(client, sender);
        var pendingUser = await ReadUserAsync(app, user.Id);
        Assert.Equal(Email, pendingUser.Email);
        Assert.Equal(user.EmailVerifiedAt, pendingUser.EmailVerifiedAt);

        using var confirmed = await ConfirmAsync(client, code);
        using var replayed = await ConfirmAsync(client, code);
        Assert.Equal(HttpStatusCode.NoContent, confirmed.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, replayed.StatusCode);

        var updatedUser = await ReadUserAsync(app, user.Id);
        Assert.Equal(NewEmail, updatedUser.Email);
        Assert.True(updatedUser.EmailVerifiedAt > user.EmailVerifiedAt);
        Assert.Equal(updatedUser.UpdatedAt, updatedUser.EmailVerifiedAt);

        using var oldLogin = await LoginAsync(client, Email);
        using var newLogin = await LoginAsync(client, NewEmail);
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);
    }

    [Fact]
    public async Task ChangeEmail_RequiresAuthenticationAndValidEmail()
    {
        var sender = new RecordingEmailSender();
        await using var app = await StartHostAsync(CreateUser(Email), sender);
        using var client = CreateClient(app);

        using var anonymousSend = await SendAsync(client, NewEmail);
        using var anonymousConfirm = await ConfirmAsync(client, "123456");
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousSend.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousConfirm.StatusCode);

        await AuthenticateAsync(client, Email);
        using var malformedEmail = await SendAsync(client, "invalid-email");
        using var unchangedEmail = await SendAsync(client, Email);
        Assert.Equal(HttpStatusCode.BadRequest, malformedEmail.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, unchangedEmail.StatusCode);
        Assert.Empty(sender.Messages);
    }

    [Fact]
    public async Task ConfirmChangeEmail_RejectsCodeFromAnotherAccount()
    {
        var sender = new RecordingEmailSender();
        var user = CreateUser(Email);
        var otherUser = CreateUser(OtherEmail);
        await using var app = await StartHostAsync(user, sender);
        await AddUserAsync(app, otherUser);
        using var client = CreateClient(app);
        using var otherClient = CreateClient(app);
        await AuthenticateAsync(client, Email);
        await AuthenticateAsync(otherClient, OtherEmail);

        var code = await SendCodeAsync(client, sender);
        using var unauthorizedChange = await ConfirmAsync(otherClient, code);
        using var ownerChange = await ConfirmAsync(client, code);

        Assert.Equal(HttpStatusCode.BadRequest, unauthorizedChange.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, ownerChange.StatusCode);
        Assert.Equal(OtherEmail, (await ReadUserAsync(app, otherUser.Id)).Email);
    }

    [Fact]
    public async Task SendChangeEmail_ReusesThePendingRequestForTheSameAddressAndReplacesItForAnother()
    {
        var sender = new RecordingEmailSender();
        var user = CreateUser(Email);
        await using var app = await StartHostAsync(user, sender);
        using var client = CreateClient(app);
        await AuthenticateAsync(client, Email);

        var firstCode = await SendCodeAsync(client, sender);
        using var duplicate = await SendAsync(client, NewEmail);
        Assert.Equal(HttpStatusCode.NoContent, duplicate.StatusCode);
        Assert.Single(sender.Messages);

        var replacementCode = await SendCodeAsync(client, sender, OtherEmail);
        using var superseded = await ConfirmAsync(client, firstCode);
        using var replaced = await ConfirmAsync(client, replacementCode);
        Assert.Equal(HttpStatusCode.BadRequest, superseded.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, replaced.StatusCode);
        Assert.Equal(OtherEmail, (await ReadUserAsync(app, user.Id)).Email);
    }

    [Fact]
    public async Task SendChangeEmail_AllowsRetryAfterDeliveryFails()
    {
        var sender = new RecordingEmailSender(failFirstSend: true);
        var user = CreateUser(Email);
        await using var app = await StartHostAsync(user, sender);
        using var client = CreateClient(app);
        await AuthenticateAsync(client, Email);

        using var failed = await SendAsync(client, NewEmail);
        Assert.Equal(HttpStatusCode.InternalServerError, failed.StatusCode);
        Assert.Empty(sender.Messages);
        Assert.Equal(Email, (await ReadUserAsync(app, user.Id)).Email);

        var code = await SendCodeAsync(client, sender);
        using var confirmed = await ConfirmAsync(client, code);
        Assert.Equal(HttpStatusCode.NoContent, confirmed.StatusCode);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ConfirmChangeEmail_RejectsExpiredOrExhaustedCode(bool expireCode)
    {
        var sender = new RecordingEmailSender();
        var user = CreateUser(Email);
        await using var app = await StartHostAsync(user, sender);
        using var client = CreateClient(app);
        await AuthenticateAsync(client, Email);
        var code = await SendCodeAsync(client, sender);

        if (expireCode)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            var issuedCode = await dbContext.VerificationCodes.SingleAsync();
            Assert.Equal(TimeSpan.FromMinutes(10), issuedCode.ExpiresAt - issuedCode.CreatedAt);
            issuedCode.ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(-1);
            await dbContext.SaveChangesAsync();
        }
        else
        {
            var wrongCode = code == "123456" ? "654321" : "123456";
            for (var attempt = 0; attempt < 3; attempt++)
            {
                using var invalid = await ConfirmAsync(client, wrongCode);
                Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
            }
        }

        using var confirmed = await ConfirmAsync(client, code);
        Assert.Equal(HttpStatusCode.BadRequest, confirmed.StatusCode);
        Assert.Equal(Email, (await ReadUserAsync(app, user.Id)).Email);
    }

    [Fact]
    public async Task ChangeEmail_RejectsAnAddressAlreadyTakenDuringEitherStep()
    {
        var sender = new RecordingEmailSender();
        var user = CreateUser(Email);
        await using var app = await StartHostAsync(user, sender);
        using var client = CreateClient(app);
        await AuthenticateAsync(client, Email);
        await AddUserAsync(app, CreateUser(OtherEmail));

        using var unavailableAtSend = await SendAsync(client, OtherEmail);
        Assert.Equal(HttpStatusCode.Conflict, unavailableAtSend.StatusCode);
        Assert.Empty(sender.Messages);

        var code = await SendCodeAsync(client, sender);
        await AddUserAsync(app, CreateUser(NewEmail));
        using var unavailableAtConfirm = await ConfirmAsync(client, code);
        Assert.Equal(HttpStatusCode.Conflict, unavailableAtConfirm.StatusCode);
        Assert.Equal(Email, (await ReadUserAsync(app, user.Id)).Email);
    }

    [Fact]
    public async Task ChangeEmail_InvalidatesThePasswordResetCodeSentToTheOldAddress()
    {
        var sender = new RecordingEmailSender();
        await using var app = await StartHostAsync(CreateUser(Email), sender);
        using var client = CreateClient(app);
        using var sendReset = await client.PostAsJsonAsync("/api/auth/reset-password/send", new { email = Email });
        Assert.Equal(HttpStatusCode.NoContent, sendReset.StatusCode);
        var resetMessage = Assert.Single(sender.Messages);
        Assert.Equal(Email, resetMessage.To);
        var resetCode = ReadCode(resetMessage);

        await AuthenticateAsync(client, Email);
        var changeCode = await SendCodeAsync(client, sender);
        using var confirm = await ConfirmAsync(client, changeCode);
        Assert.Equal(HttpStatusCode.NoContent, confirm.StatusCode);

        using var reset = await client.PostAsJsonAsync("/api/auth/reset-password/confirm", new
        {
            email = NewEmail,
            code = resetCode,
            newPassword = "Updated-Test-Password2",
            repeatNewPassword = "Updated-Test-Password2"
        });
        Assert.Equal(HttpStatusCode.BadRequest, reset.StatusCode);

        using var sendNewReset = await client.PostAsJsonAsync("/api/auth/reset-password/send", new { email = NewEmail });
        Assert.Equal(HttpStatusCode.NoContent, sendNewReset.StatusCode);
        Assert.Equal(2, sender.Messages.Count(message => message.To == NewEmail));
    }

    private static User CreateUser(string email) => new()
    {
        Id = Guid.NewGuid(),
        Email = email,
        EmailVerifiedAt = DateTimeOffset.UtcNow.AddDays(-1),
        Status = AccountStatus.Active
    };

    private static Task<WebApplication> StartHostAsync(User user, RecordingEmailSender sender) =>
        StartAsync(user, Password, configureServices: services =>
            services.Replace(ServiceDescriptor.Singleton<IEmailSender>(sender)));

    private static async Task AuthenticateAsync(HttpClient client, string email)
    {
        using var response = await LoginAsync(client, email);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var credentials = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(credentials);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", credentials.AccessToken);
    }

    private static async Task AddUserAsync(WebApplication app, User user)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
        user.PasswordHash = hasher.Hash(user, Password);
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
    }

    private static async Task<User> ReadUserAsync(WebApplication app, Guid userId)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        return await dbContext.Users.SingleAsync(user => user.Id == userId);
    }

    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string email) =>
        client.PostAsJsonAsync("/api/auth/login", new { email, password = Password, deviceId = Guid.NewGuid() });

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, string newEmail) =>
        client.PostAsJsonAsync(SendPath, new { newEmail });

    private static Task<HttpResponseMessage> ConfirmAsync(HttpClient client, string code) =>
        client.PostAsJsonAsync(ConfirmPath, new { code });

    private static async Task<string> SendCodeAsync(HttpClient client, RecordingEmailSender sender, string newEmail = NewEmail)
    {
        using var response = await SendAsync(client, newEmail);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        return ReadCode(Assert.Single(sender.Messages, message => message.To == newEmail));
    }

    private static string ReadCode(EmailMessage message)
    {
        var code = Regex.Match(message.TextBody, @"\b[0-9]{6}\b");
        Assert.True(code.Success);
        return code.Value;
    }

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
