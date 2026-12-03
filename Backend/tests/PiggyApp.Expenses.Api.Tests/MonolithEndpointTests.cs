using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Infrastructure.Persistance;
using PiggyApp.Identity.Application.Abstractions.Authentication;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Threads.Application.Threads.Dtos;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadParticipants;
using Xunit;
using Program = PiggyApp.Backend.Program;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class MonolithEndpointTests
{
    [Fact]
    public async Task SingleHost_UsesSharedAuthenticationAndPreservesThreadMembershipForExpenses()
    {
        using var rsa = RSA.Create(2048);
        var threadId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
        var member = new User { Id = Guid.NewGuid(), Email = "member@example.test", Status = AccountStatus.Active };
        var outsider = new User { Id = Guid.NewGuid(), Email = "outsider@example.test", Status = AccountStatus.Active };
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(Program).Assembly.FullName,
            EnvironmentName = Environments.Development,
            Args = []
        });
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:PublicKeyPem"] = rsa.ExportSubjectPublicKeyInfoPem(),
            ["Jwt:PrivateKeyPem"] = rsa.ExportPkcs8PrivateKeyPem(),
            ["Jwt:Issuer"] = "test-issuer",
            ["Jwt:Audience"] = "test-audience",
            ["Jwt:AccessTokenExpirationMinutes"] = "15",
            ["Ocr:Endpoint"] = "https://ocr.example.test/",
            ["Ocr:ApiKey"] = "test-api-key",
            ["ConnectionStrings:PiggyApp"] = "Server=localhost;Database=piggyapp-test;User ID=test;Password=test"
        });
        Program.ConfigureServices(builder);

        var expensesOptions = new DbContextOptionsBuilder<ExpensesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        builder.Services.Replace(ServiceDescriptor.Scoped(_ => new ExpensesDbContext(expensesOptions)));
        builder.Services.Replace(ServiceDescriptor.Scoped<IRequestHandler<GetThreadParticipantsQuery,
            ApplicationResult<ThreadParticipantsResponseDto>>>(services =>
                new ThreadParticipantsHandler(services.GetRequiredService<IUserContext>(), threadId, memberId, member.Id)));

        await using var app = builder.Build();
        Program.ConfigureApplication(app);
        await app.StartAsync();
        using var client = new HttpClient
        {
            BaseAddress = new Uri(Assert.Single(app.Urls)),
            Timeout = TimeSpan.FromSeconds(15)
        };

        using var health = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);

        var balancesPath = $"/api/threads/{threadId}/balances";
        using var identity = await client.PostAsync("/api/auth/logout-all-devices", null);
        using var userProfile = await client.GetAsync("/api/currencies");
        using var threads = await client.GetAsync($"/api/threads/{threadId}");
        using var expenses = await client.GetAsync(balancesPath);
        Assert.Equal(HttpStatusCode.Unauthorized, identity.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, userProfile.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, threads.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, expenses.StatusCode);

        using var scope = app.Services.CreateScope();
        var tokens = scope.ServiceProvider.GetRequiredService<IJwtTokenService>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GenerateAccessToken(member));
        using var success = await client.GetAsync(balancesPath);
        Assert.Equal(HttpStatusCode.OK, success.StatusCode);
        var balances = await success.Content.ReadFromJsonAsync<ThreadBalancesResponseDto>();
        Assert.NotNull(balances);
        Assert.Equal(threadId, balances.ThreadId);
        Assert.Equal("PLN", balances.CurrencyCode);
        Assert.Equal(new MemberBalanceResponseDto(memberId, "Member", member.Id, true, 0m), Assert.Single(balances.Members));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GenerateAccessToken(outsider));
        using var forbidden = await client.GetAsync(balancesPath);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private sealed class ThreadParticipantsHandler(IUserContext userContext, Guid threadId, Guid memberId, Guid profileId)
        : IRequestHandler<GetThreadParticipantsQuery, ApplicationResult<ThreadParticipantsResponseDto>>
    {
        public Task<ApplicationResult<ThreadParticipantsResponseDto>> Handle(
            GetThreadParticipantsQuery request, CancellationToken cancellationToken)
        {
            Assert.Equal(threadId, request.ThreadId);
            var result = userContext.IsAuthenticated && userContext.UserId == profileId
                ? ApplicationResult<ThreadParticipantsResponseDto>.Success(new(threadId, "PLN",
                    [new(memberId, "Member", profileId, true)]))
                : ApplicationResult<ThreadParticipantsResponseDto>.Failure(new Forbidden("Not a member."));
            return Task.FromResult(result);
        }
    }
}
