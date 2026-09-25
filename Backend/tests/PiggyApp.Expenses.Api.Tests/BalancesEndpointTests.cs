using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Api.Controllers;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Application.Expenses.Queries.GetBalances;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class BalancesEndpointTests
{
    [Fact]
    public async Task Get_WhenAuthenticated_ReturnsBalancesWithMemberIdentityAndThreadCurrency()
    {
        var threadId = Guid.NewGuid();
        var expected = new ThreadBalancesResponseDto(threadId, "PLN",
        [
            new(Guid.NewGuid(), "Anna", Guid.NewGuid(), true, -12.50m),
            new(Guid.NewGuid(), "Guest", null, true, 12.50m),
            new(Guid.NewGuid(), null, null, false, 8.75m),
            new(Guid.NewGuid(), "New member", Guid.NewGuid(), true, 0m)
        ]);
        var handler = new StubHandler(ApplicationResult<ThreadBalancesResponseDto>.Success(expected));
        await using var app = await StartAppAsync(handler);
        using var client = CreateClient(app, authenticated: true);

        using var response = await client.GetAsync($"/api/threads/{threadId}/balances");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var actual = await response.Content.ReadFromJsonAsync<ThreadBalancesResponseDto>();
        Assert.NotNull(actual);
        Assert.Equal(expected.ThreadId, actual.ThreadId);
        Assert.Equal(expected.CurrencyCode, actual.CurrencyCode);
        Assert.Equal(expected.Members, actual.Members);
        Assert.Equal(new GetBalancesQuery(threadId), handler.Request);
        Assert.Equal(1, handler.Calls);
        Assert.True(handler.CancellationToken.CanBeCanceled);
    }

    [Fact]
    public async Task Get_WithoutAuthentication_ReturnsUnauthorizedWithoutDispatchingQuery()
    {
        var threadId = Guid.NewGuid();
        var handler = new StubHandler(ApplicationResult<ThreadBalancesResponseDto>.Success(
            new ThreadBalancesResponseDto(threadId, "PLN", [])));
        await using var app = await StartAppAsync(handler);
        using var client = CreateClient(app, authenticated: false);

        using var response = await client.GetAsync($"/api/threads/{threadId}/balances");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(0, handler.Calls);
        Assert.Null(handler.Request);
    }

    [Theory]
    [InlineData(403)]
    [InlineData(404)]
    [InlineData(502)]
    public async Task Get_WhenQueryFails_ReturnsStandardProblemDetails(int status)
    {
        IApplicationError error = status switch
        {
            403 => new Forbidden("Not a thread member."),
            404 => new NotFound("Thread does not exist."),
            _ => new BadGateway("Threads service is unavailable.")
        };
        var handler = new StubHandler(ApplicationResult<ThreadBalancesResponseDto>.Failure(error));
        await using var app = await StartAppAsync(handler);
        using var client = CreateClient(app, authenticated: true);
        var threadId = Guid.NewGuid();
        var path = $"/api/threads/{threadId}/balances";

        using var response = await client.GetAsync(path);

        Assert.Equal((HttpStatusCode)status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(status, body.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(((HttpStatusCode)status).ToString(), body.RootElement.GetProperty("title").GetString());
        Assert.Equal(error.Message, body.RootElement.GetProperty("detail").GetString());
        Assert.Equal(path, body.RootElement.GetProperty("instance").GetString());
        Assert.False(body.RootElement.TryGetProperty("members", out _));
        Assert.Equal(new GetBalancesQuery(threadId), handler.Request);
        Assert.Equal(1, handler.Calls);
    }

    private static async Task<WebApplication> StartAppAsync(StubHandler handler)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(BalancesController).Assembly.FullName,
            Args = []
        });
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        builder.Services.AddControllers().AddApplicationPart(typeof(BalancesController).Assembly);
        builder.Services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(BalancesController).Assembly));
        builder.Services.AddSingleton<IRequestHandler<GetBalancesQuery, ApplicationResult<ThreadBalancesResponseDto>>>(handler);
        builder.Services.AddAuthentication("Test").AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>("Test", _ => { });
        builder.Services.AddAuthorization();
        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        await app.StartAsync();
        return app;
    }

    private static HttpClient CreateClient(WebApplication app, bool authenticated)
    {
        var client = new HttpClient { BaseAddress = new Uri(Assert.Single(app.Urls)) };
        if (authenticated)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "test-access-token");
        return client;
    }

    private sealed class StubHandler(ApplicationResult<ThreadBalancesResponseDto> result)
        : IRequestHandler<GetBalancesQuery, ApplicationResult<ThreadBalancesResponseDto>>
    {
        public int Calls { get; private set; }
        public GetBalancesQuery? Request { get; private set; }
        public CancellationToken CancellationToken { get; private set; }

        public Task<ApplicationResult<ThreadBalancesResponseDto>> Handle(GetBalancesQuery request, CancellationToken cancellationToken)
        {
            Calls++;
            Request = request;
            CancellationToken = cancellationToken;
            return Task.FromResult(result);
        }
    }

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (Request.Headers.Authorization != "Bearer test-access-token")
                return Task.FromResult(AuthenticateResult.NoResult());

            var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())], Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
        }
    }
}
