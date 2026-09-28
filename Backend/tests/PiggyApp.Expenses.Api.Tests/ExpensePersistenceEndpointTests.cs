using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Integrations.Currencies.Abstractions.Models;
using PiggyApp.Backend.Integrations.Currencies.Abstractions.Services;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Expenses.Api.Controllers;
using PiggyApp.Expenses.Api.Models.Expenses;
using PiggyApp.Expenses.Application.Abstractions;
using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Application.Extensions;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Infrastructure.Persistance;
using PiggyApp.Expenses.Infrastructure.Repositories;
using PiggyApp.Expenses.Infrastructure.Services.Auth;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class ExpensePersistenceEndpointTests
{
    [Fact]
    public async Task PostThenPatch_PersistsCompleteAggregateAcrossRequestScopes()
    {
        var context = new TestContext();
        await using var app = await StartAppAsync(context);
        using var client = new HttpClient { BaseAddress = new Uri(Assert.Single(app.Urls)) };
        var path = $"/api/threads/{context.ThreadId}/expenses";
        var body = new CreateExpenseRequestDto("Dinner", "EUR", context.UtcNow.AddDays(-1), context.MemberId,
            [new(context.MemberId, 10m), new(context.OtherMemberId, 5m)],
            [new("Dinner", 6.25m, 2m, 1, [context.MemberId, context.OtherMemberId], 0),
             new("Coffee", 2.5m, 1m, 1, [context.OtherMemberId], 1)]);

        using var created = await client.PostAsJsonAsync(path, body);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var expense = await created.Content.ReadFromJsonAsync<ExpenseDetailsResponseDto>();
        Assert.NotNull(expense);
        Assert.Equal(context.MemberId, expense.CreatedByThreadMemberId);
        Assert.Equal(15m, expense.TotalOriginalCurrency);
        Assert.Equal(63m, expense.TotalThreadCurrency);
        Assert.Equal(2, expense.Items.Count);
        Assert.Equal(2, expense.Payers.Count);
        Assert.All(expense.Items, item => Assert.Equal(1, item.SplitMethod.Id));
        Assert.Equal(15m, expense.Items.SelectMany(item => item.Allocations).Sum(allocation => allocation.AmountOwedOriginalCurrency));
        Assert.Equal(63m, expense.Payers.Sum(payer => payer.AmountPaidThreadCurrency));

        var fetched = await client.GetFromJsonAsync<ExpenseDetailsResponseDto>(created.Headers.Location);
        Assert.Equivalent(expense, fetched, strict: true);

        // Reuse one tracked payer, remove another, and replace items/allocations in a new request scope.
        using var patched = await client.PatchAsJsonAsync(created.Headers.Location,
            new ExpensePatchRequestDto("Updated dinner", [new(context.MemberId, 20m)],
                [new("Updated product", 10m, 2m, 1, [context.MemberId, context.OtherMemberId], 0)]));
        Assert.Equal(HttpStatusCode.OK, patched.StatusCode);
        var updated = await patched.Content.ReadFromJsonAsync<ExpenseDetailsResponseDto>();
        Assert.NotNull(updated);
        Assert.Equal(expense.Id, updated.Id);
        Assert.Equal("Updated dinner", updated.Name);
        Assert.Equal(20m, updated.TotalOriginalCurrency);
        Assert.Equal(84m, updated.TotalThreadCurrency);
        var updatedItem = Assert.Single(updated.Items);
        Assert.Equal(1, updatedItem.SplitMethod.Id);
        Assert.DoesNotContain(expense.Items, item => item.Id == updatedItem.Id);
        Assert.Equal(context.MemberId, Assert.Single(updated.Payers).ThreadMemberId);

        var reloaded = await client.GetFromJsonAsync<ExpenseDetailsResponseDto>(created.Headers.Location);
        Assert.Equivalent(updated, reloaded, strict: true);

        // Omitted collections must survive model binding, mapping and persistence unchanged.
        using var renamed = await client.PatchAsJsonAsync(created.Headers.Location, new { Name = "Renamed" });
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        var renamedExpense = await client.GetFromJsonAsync<ExpenseDetailsResponseDto>(created.Headers.Location);
        Assert.NotNull(renamedExpense);
        Assert.Equal("Renamed", renamedExpense.Name);
        Assert.Equivalent(updated.Items, renamedExpense.Items, strict: true);
        Assert.Equivalent(updated.Payers, renamedExpense.Payers, strict: true);

        using var invalid = await client.PatchAsJsonAsync(created.Headers.Location,
            new ExpensePatchRequestDto("Must not be saved", [new(context.MemberId, 1m)], null));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var afterFailure = await client.GetFromJsonAsync<ExpenseDetailsResponseDto>(created.Headers.Location);
        Assert.Equivalent(renamedExpense, afterFailure, strict: true);

        await using var scope = app.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<ExpensesDbContext>();
        Assert.Equal(1, await database.Expenses.CountAsync());
        Assert.Equal(1, await database.ExpenseItems.CountAsync());
        Assert.Equal(1, await database.ExpensePayers.CountAsync());
        Assert.Equal(2, await database.ExpenseItemAllocations.CountAsync());
    }

    [Fact]
    public async Task Post_WithInvalidPayers_DoesNotPersistPartialExpense()
    {
        var context = new TestContext();
        await using var app = await StartAppAsync(context);
        using var client = new HttpClient { BaseAddress = new Uri(Assert.Single(app.Urls)) };

        using var response = await client.PostAsJsonAsync($"/api/threads/{context.ThreadId}/expenses",
            new CreateExpenseRequestDto("Invalid", "EUR", context.UtcNow, context.MemberId,
                [new(context.MemberId, 1m)], [new("Product", 10m, 1m, 1, [context.MemberId])]));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        await using var scope = app.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<ExpensesDbContext>();
        Assert.Empty(await database.Expenses.ToListAsync());
        Assert.Empty(await database.ExpenseItems.ToListAsync());
        Assert.Empty(await database.ExpensePayers.ToListAsync());
        Assert.Empty(await database.ExpenseItemAllocations.ToListAsync());
    }

    [Fact]
    public async Task Post_WithoutOptionalCollections_PersistsEmptyExpense()
    {
        var context = new TestContext();
        await using var app = await StartAppAsync(context);
        using var client = new HttpClient { BaseAddress = new Uri(Assert.Single(app.Urls)) };

        using var response = await client.PostAsJsonAsync($"/api/threads/{context.ThreadId}/expenses",
            new { Name = "Empty", OriginalCurrencyCode = "EUR", ExpenseDate = context.UtcNow, CreatedByThreadMemberId = context.MemberId });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var expense = await client.GetFromJsonAsync<ExpenseDetailsResponseDto>(response.Headers.Location);
        Assert.NotNull(expense);
        Assert.Equal(0m, expense.TotalOriginalCurrency);
        Assert.Empty(expense.Items);
        Assert.Empty(expense.Payers);
    }

    [Theory]
    [InlineData(2, false)]
    [InlineData(1, true)]
    public async Task Post_WithInvalidSplit_ReturnsValidationErrorWithoutSaving(int splitTypeId, bool missingMembers)
    {
        var context = new TestContext();
        await using var app = await StartAppAsync(context);
        using var client = new HttpClient { BaseAddress = new Uri(Assert.Single(app.Urls)) };

        using var response = await client.PostAsJsonAsync($"/api/threads/{context.ThreadId}/expenses",
            new CreateExpenseRequestDto("Invalid split", "EUR", context.UtcNow, context.MemberId,
                [new(context.MemberId, 10m)],
                [new("Product", 10m, 1m, splitTypeId, missingMembers ? null! : [context.MemberId])]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        await using var scope = app.Services.CreateAsyncScope();
        Assert.Empty(await scope.ServiceProvider.GetRequiredService<ExpensesDbContext>().Expenses.ToListAsync());
    }

    [Theory]
    [InlineData("creator", HttpStatusCode.OK)]
    [InlineData("payer", HttpStatusCode.OK)]
    [InlineData("unrelated", HttpStatusCode.Forbidden)]
    [InlineData("revoked-creator", HttpStatusCode.Forbidden)]
    [InlineData("unauthenticated-creator", HttpStatusCode.Unauthorized)]
    public async Task Patch_RequiresCurrentMembershipAndCreatorOrPayerPermission(string actor, HttpStatusCode expectedStatus)
    {
        var context = new TestContext();
        await using var app = await StartAppAsync(context);
        using var client = new HttpClient { BaseAddress = new Uri(Assert.Single(app.Urls)) };
        var expense = await CreateExpenseWithAnotherPayerAsync(client, context);
        Assert.Equal(context.MemberId, expense.CreatedByThreadMemberId);
        Assert.Equal(context.OtherMemberId, Assert.Single(expense.Payers).ThreadMemberId);

        if (actor is "payer" or "unrelated")
        {
            context.UserId = Guid.NewGuid();
            context.ActingMemberId = actor == "payer" ? context.OtherMemberId : Guid.NewGuid();
        }
        context.MembershipDenied = actor == "revoked-creator";
        context.IsAuthenticated = actor != "unauthenticated-creator";

        using var response = await client.PatchAsJsonAsync(
            $"/api/threads/{context.ThreadId}/expenses/{expense.Id}", new { Name = "Updated by current member" });

        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal(context.IsAuthenticated ? 1 : 0, context.MembershipCalls);
        if (context.IsAuthenticated)
        {
            Assert.NotNull(context.LastMemberQuery);
            Assert.Equal(context.ThreadId, context.LastMemberQuery.ThreadId);
            Assert.Equal(context.UserId, context.LastMemberQuery.ProfileId);
        }
        await using var scope = app.Services.CreateAsyncScope();
        var persisted = await scope.ServiceProvider.GetRequiredService<ExpensesDbContext>()
            .Expenses.AsNoTracking().SingleAsync();
        Assert.Equal(expectedStatus == HttpStatusCode.OK ? "Updated by current member" : "Dinner", persisted.Name.Value);
        Assert.Equal(context.MemberId, persisted.CreatedByThreadMemberId);
    }

    [Fact]
    public async Task Patch_CreatorOfExpenseWithoutPayers_CanRenameIt()
    {
        var context = new TestContext();
        await using var app = await StartAppAsync(context);
        using var client = new HttpClient { BaseAddress = new Uri(Assert.Single(app.Urls)) };
        using var created = await client.PostAsJsonAsync($"/api/threads/{context.ThreadId}/expenses",
            new { Name = "Empty", OriginalCurrencyCode = "EUR", ExpenseDate = context.UtcNow, CreatedByThreadMemberId = context.MemberId });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        using var response = await client.PatchAsJsonAsync(created.Headers.Location, new { Name = "Renamed empty expense" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await client.GetFromJsonAsync<ExpenseDetailsResponseDto>(created.Headers.Location);
        Assert.NotNull(updated);
        Assert.Equal("Renamed empty expense", updated.Name);
        Assert.Equal(context.MemberId, updated.CreatedByThreadMemberId);
        Assert.Empty(updated.Payers);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("different-thread")]
    [InlineData("deleted")]
    public async Task Patch_CreatorCannotModifyUnavailableExpense(string unavailableCase)
    {
        var context = new TestContext();
        await using var app = await StartAppAsync(context);
        using var client = new HttpClient { BaseAddress = new Uri(Assert.Single(app.Urls)) };
        var expense = await CreateExpenseWithAnotherPayerAsync(client, context);
        if (unavailableCase == "deleted")
        {
            await using var deleteScope = app.Services.CreateAsyncScope();
            var database = deleteScope.ServiceProvider.GetRequiredService<ExpensesDbContext>();
            var existing = await database.Expenses.SingleAsync();
            Assert.True(existing.Delete(context.UtcNow).IsSuccess);
            await database.SaveChangesAsync();
        }
        var threadId = unavailableCase == "different-thread" ? Guid.NewGuid() : context.ThreadId;
        var expenseId = unavailableCase == "missing" ? Guid.NewGuid() : expense.Id;

        using var response = await client.PatchAsJsonAsync(
            $"/api/threads/{threadId}/expenses/{expenseId}", new { Name = "Must not be saved" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(0, context.MembershipCalls);
        await using var scope = app.Services.CreateAsyncScope();
        var persisted = await scope.ServiceProvider.GetRequiredService<ExpensesDbContext>()
            .Expenses.AsNoTracking().SingleAsync();
        Assert.Equal("Dinner", persisted.Name.Value);
    }

    private static async Task<ExpenseDetailsResponseDto> CreateExpenseWithAnotherPayerAsync(HttpClient client, TestContext context)
    {
        using var response = await client.PostAsJsonAsync($"/api/threads/{context.ThreadId}/expenses",
            new CreateExpenseRequestDto("Dinner", "EUR", context.UtcNow, context.MemberId,
                [new(context.OtherMemberId, 10m)], [new("Dinner", 10m, 1m, 1, [context.MemberId, context.OtherMemberId])]));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var expense = await response.Content.ReadFromJsonAsync<ExpenseDetailsResponseDto>();
        Assert.NotNull(expense);
        return expense;
    }

    private static async Task<WebApplication> StartAppAsync(TestContext context)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(ExpensesController).Assembly.FullName,
            Args = []
        });
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        builder.Logging.ClearProviders().AddConsole();
        builder.Services.AddControllers().AddApplicationPart(typeof(ExpensesController).Assembly);
        builder.Services.AddApplication();
        var databaseName = Guid.NewGuid().ToString();
        builder.Services.AddDbContext<ExpensesDbContext>(options => options.UseInMemoryDatabase(databaseName));
        builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<IExpenseAuthorizationService, ExpenseAuthorizationService>();
        builder.Services.AddSingleton<IUserContext>(context);
        builder.Services.AddSingleton<IDateTimeProvider>(context);
        builder.Services.AddSingleton<IThreadClient>(context);
        builder.Services.AddSingleton<IThreadMemberClient>(context);
        builder.Services.AddSingleton<ICurrencyCatalog>(context);
        builder.Services.AddSingleton<ICurrenciesFxRateService>(context);
        var app = builder.Build();
        await using (var scope = app.Services.CreateAsyncScope())
            await scope.ServiceProvider.GetRequiredService<ExpensesDbContext>().Database.EnsureCreatedAsync();
        app.MapControllers();
        await app.StartAsync();
        return app;
    }

    private sealed class TestContext : IUserContext, IDateTimeProvider, IThreadClient, IThreadMemberClient,
        ICurrencyCatalog, ICurrenciesFxRateService
    {
        public Guid ThreadId { get; } = Guid.NewGuid();
        public Guid MemberId { get; } = Guid.NewGuid();
        public Guid OtherMemberId { get; } = Guid.NewGuid();
        public Guid? UserId { get; set; } = Guid.NewGuid();
        public bool IsAuthenticated { get; set; } = true;
        public Guid? ActingMemberId { get; set; }
        public bool MembershipDenied { get; set; }
        public int MembershipCalls { get; private set; }
        public GetThreadMemberQuery? LastMemberQuery { get; private set; }
        public string Email => "member@example.com";
        public string? AccessToken => "test-access-token";
        public DateTimeOffset UtcNow => new(2026, 9, 27, 12, 0, 0, TimeSpan.Zero);

        public Task<ApplicationResult<ThreadPreviewResponseDto>> GetThreadPreviewAsync(Guid threadId, string accessToken, CancellationToken ct) =>
            Task.FromResult(ApplicationResult<ThreadPreviewResponseDto>.Success(new(threadId, "Thread", "PLN", new(1, "GROUP", "Group"), UtcNow)));

        public Task<ApplicationResult<ThreadDetailsResponseDto>> GetThreadByIdAsync(Guid threadId, string accessToken, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task<ApplicationResult<ThreadParticipantsResponseDto>> GetThreadParticipantsAsync(Guid threadId, string accessToken, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task<ApplicationResult<ThreadMemberResponseDto>> GetThreadMemberAsync(GetThreadMemberQuery query, string accessToken, CancellationToken ct = default)
        {
            MembershipCalls++;
            LastMemberQuery = query;
            return Task.FromResult(MembershipDenied
                ? ApplicationResult<ThreadMemberResponseDto>.Failure(new Forbidden("Membership is no longer active."))
                : ApplicationResult<ThreadMemberResponseDto>.Success(new(ActingMemberId ?? MemberId, "Member", UserId, new(1, "Member"), ThreadId)));
        }

        public Task<ApplicationResult<IReadOnlyList<CurrencyMetadata>>> GetByCodesAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default) =>
            Task.FromResult(ApplicationResult<IReadOnlyList<CurrencyMetadata>>.Success(codes.Select(code => new CurrencyMetadata(code, 2)).ToArray()));

        public Task<ApplicationResult<CurrencyFxRate>> GetCurrencyFxRateAsync(string currencyCodeFrom, string currencyCodeTo, CancellationToken ct = default) =>
            Task.FromResult(ApplicationResult<CurrencyFxRate>.Success(new(currencyCodeFrom, currencyCodeTo, 4.2m)));

        public Task<ApplicationResult<IEnumerable<CurrencyFxRate>>> GetCurrencyFxRatesAsync(string currencyCode, CancellationToken ct = default) =>
            throw new NotSupportedException();
    }
}
