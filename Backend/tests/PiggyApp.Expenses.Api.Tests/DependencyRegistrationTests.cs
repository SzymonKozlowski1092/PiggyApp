using System.Security.Cryptography;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using PiggyApp.Shared.Abstractions.Services.Ocr.Services;
using PiggyApp.Shared.Integrations.Ocr.Configuration;
using PiggyApp.Shared.Integrations.Ocr.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Expenses.Application.Expenses.Commands.CreateExpense;
using PiggyApp.Expenses.Application.Expenses.Commands.ParseExpenseReceipt;
using PiggyApp.Expenses.Application.Expenses.Commands.UpdateExpense;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Application.Expenses.Queries.GetBalances;
using PiggyApp.Expenses.Application.Expenses.Queries.GetExpenseById;
using PiggyApp.Expenses.Application.Expenses.Queries.GetExpensesByThreadId;
using PiggyApp.Expenses.Application.Settlements.Commands.CreateSettlement;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;
using PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementById;
using PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementsByThreadId;
using Xunit;
using Program = PiggyApp.Backend.Program;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class DependencyRegistrationTests
{
    [Fact]
    public async Task ProductionRegistrations_ResolveEveryExpensesApplicationHandler()
    {
        using var rsa = RSA.Create(2048);
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(Program).Assembly.FullName,
            Args = []
        });
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:PublicKeyPem"] = rsa.ExportSubjectPublicKeyInfoPem(),
            ["Jwt:PrivateKeyPem"] = rsa.ExportPkcs8PrivateKeyPem(),
            ["Jwt:Issuer"] = "test-issuer",
            ["Jwt:Audience"] = "test-audience",
            ["Ocr:Endpoint"] = "https://ocr.example.test/",
            ["Ocr:ApiKey"] = "test-api-key",
            ["ConnectionStrings:PiggyApp"] = "Server=localhost;Database=piggyapp-test;User Id=test;Password=test;TrustServerCertificate=True"
        });
        Program.ConfigureServices(builder);
        await using var app = builder.Build();
        using var scope = app.Services.CreateScope();

        var ocrOptions = scope.ServiceProvider.GetRequiredService<IOptions<OcrOptions>>().Value;
        Assert.Equal("https://ocr.example.test/", ocrOptions.Endpoint);
        Assert.Equal("test-api-key", ocrOptions.ApiKey);
        Assert.IsType<AzureReceiptParser>(scope.ServiceProvider.GetRequiredService<IReceiptParser>());

        Resolve<CreateExpenseCommand, ExpenseDetailsResponseDto>(scope.ServiceProvider);
        Resolve<ParseExpenseReceiptCommand, ExpenseReceiptDraftResponseDto>(scope.ServiceProvider);
        Resolve<UpdateExpenseCommand, ExpenseDetailsResponseDto>(scope.ServiceProvider);
        Resolve<GetExpenseByIdQuery, ExpenseDetailsResponseDto>(scope.ServiceProvider);
        Resolve<GetExpensesByThreadIdQuery, List<ExpensePreviewResponseDto>>(scope.ServiceProvider);
        Resolve<GetBalancesQuery, ThreadBalancesResponseDto>(scope.ServiceProvider);
        Resolve<CreateSettlementCommand, SettlementResponseDto>(scope.ServiceProvider);
        Resolve<GetSettlementByIdQuery, SettlementResponseDto>(scope.ServiceProvider);
        Resolve<GetSettlementsByThreadIdQuery, List<SettlementResponseDto>>(scope.ServiceProvider);
    }

    private static void Resolve<TRequest, TResponse>(IServiceProvider services)
        where TRequest : IRequest<ApplicationResult<TResponse>> =>
        Assert.NotNull(services.GetRequiredService<IRequestHandler<TRequest, ApplicationResult<TResponse>>>());
}
