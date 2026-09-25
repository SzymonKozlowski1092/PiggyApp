using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Api.Controllers;
using PiggyApp.Expenses.Api.Models.Expenses;
using PiggyApp.Expenses.Api.Models.Settlements;
using PiggyApp.Expenses.Application.Expenses.Commands.CreateExpense;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Application.Expenses.Queries.GetExpenseById;
using PiggyApp.Expenses.Application.Settlements.Commands.CreateSettlement;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;
using PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementById;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class CreatedResourceEndpointTests
{
    [Theory]
    [InlineData("expenses")]
    [InlineData("settlements")]
    public async Task Post_ReturnsCreatedWithLocationThatResolvesToCreatedResource(string resource)
    {
        var threadId = Guid.NewGuid();
        var resourceId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
        var date = new DateTimeOffset(2026, 9, 25, 12, 0, 0, TimeSpan.Zero);
        var expense = new ExpenseDetailsResponseDto(resourceId, memberId, threadId, "Dinner", "PLN", "PLN",
            0m, 0m, date, date, [], []);
        var settlement = new SettlementResponseDto(resourceId, threadId, "PLN", memberId, Guid.NewGuid(),
            memberId, 25m, date);
        Guid? postedThreadId = null;
        (Guid ThreadId, Guid ResourceId)? queriedResource = null;

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(ExpensesController).Assembly.FullName,
            Args = []
        });
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        builder.Services.AddControllers().AddApplicationPart(typeof(ExpensesController).Assembly);
        builder.Services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(ExpensesController).Assembly));
        AddHandler<CreateExpenseCommand, ExpenseDetailsResponseDto>(builder.Services, command =>
        {
            postedThreadId = command.ThreadId;
            return expense;
        });
        AddHandler<CreateSettlementCommand, SettlementResponseDto>(builder.Services, command =>
        {
            postedThreadId = command.ThreadId;
            return settlement;
        });
        AddHandler<GetExpenseByIdQuery, ExpenseDetailsResponseDto>(builder.Services, query =>
        {
            queriedResource = (query.ThreadId, query.ExpenseId);
            return expense;
        });
        AddHandler<GetSettlementByIdQuery, SettlementResponseDto>(builder.Services, query =>
        {
            queriedResource = (query.ThreadId, query.SettlementId);
            return settlement;
        });
        await using var app = builder.Build();
        app.MapControllers();
        await app.StartAsync();
        using var client = new HttpClient { BaseAddress = new Uri(Assert.Single(app.Urls)) };
        var resourcePath = $"/api/threads/{threadId}/{resource}";
        object requestBody = resource == "expenses"
            ? new CreateExpenseRequestDto(expense.Name, expense.OriginalCurrencyCode, date, memberId)
            : new CreateSettlmentRequest(settlement.FromThreadMemberId, settlement.ToThreadMemberId, memberId, settlement.Amount);

        using var created = await client.PostAsJsonAsync(resourcePath, requestBody);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(threadId, postedThreadId);
        Assert.Equal(new Uri(client.BaseAddress, $"{resourcePath}/{resourceId}"), created.Headers.Location);
        var createdBody = await created.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(createdBody);
        Assert.Equal(resourceId, document.RootElement.GetProperty("id").GetGuid());
        Assert.Equal(threadId, document.RootElement.GetProperty("threadId").GetGuid());

        using var fetched = await client.GetAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
        Assert.Equal((threadId, resourceId), queriedResource);
        Assert.Equal(createdBody, await fetched.Content.ReadAsStringAsync());
    }

    private static void AddHandler<TRequest, TResponse>(IServiceCollection services, Func<TRequest, TResponse> response)
        where TRequest : IRequest<ApplicationResult<TResponse>> =>
        services.AddSingleton<IRequestHandler<TRequest, ApplicationResult<TResponse>>>(
            new StubHandler<TRequest, TResponse>(response));

    private sealed class StubHandler<TRequest, TResponse>(Func<TRequest, TResponse> response)
        : IRequestHandler<TRequest, ApplicationResult<TResponse>>
        where TRequest : IRequest<ApplicationResult<TResponse>>
    {
        public Task<ApplicationResult<TResponse>> Handle(TRequest request, CancellationToken cancellationToken) =>
            Task.FromResult(ApplicationResult<TResponse>.Success(response(request)));
    }
}
