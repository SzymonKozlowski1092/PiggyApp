using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Application.Currencies.Dtos;
using PiggyApp.Expenses.Application.Expenses.Factories;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;

namespace PiggyApp.Expenses.Application.Tests;

public sealed class ExpenseFactoryTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid[] Members =
    [
        Guid.Parse("00000000-0000-0000-0000-000000000001"),
        Guid.Parse("00000000-0000-0000-0000-000000000002"),
        Guid.Parse("00000000-0000-0000-0000-000000000003")
    ];

    [Fact]
    public async Task CreateAsync_uses_catalog_precision_for_both_currency_allocations()
    {
        var catalog = new FakeCurrencyCatalog([new("CLF", 4), new("KWD", 3)]);

        var result = await CreateAsync(catalog, " kwd ", "clf");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal(new[] { "CLF", "KWD" }, Assert.Single(catalog.Requests).Order());
        var expense = result.Data!;
        Assert.Equal("KWD", expense.OriginalCurrencyCode.Value);
        Assert.Equal("CLF", expense.ThreadCurrencyCode.Value);
        Assert.Equal(3, expense.OriginalCurrencyPrecision);
        Assert.Equal(4, expense.ThreadCurrencyPrecision);

        var addResult = expense.AddItem("Dinner", 10m, 1m, new EqualSplit(Members));

        Assert.True(addResult.IsSuccess, addResult.Error?.Message);
        var item = Assert.Single(expense.Items);
        var allocations = item.Allocations.OrderBy(allocation => allocation.ThreadMemberId).ToArray();
        Assert.Equal(new[] { 3.334m, 3.333m, 3.333m }, allocations.Select(allocation => allocation.AmountOwedOriginalCurrency));
        Assert.Equal(new[] { 3.3334m, 3.3333m, 3.3333m }, allocations.Select(allocation => allocation.AmountOwedThreadCurrency));
        Assert.Equal(item.LineTotalOriginalCurrency, allocations.Sum(allocation => allocation.AmountOwedOriginalCurrency));
        Assert.Equal(item.LineTotalThreadCurrency, allocations.Sum(allocation => allocation.AmountOwedThreadCurrency));
    }

    [Fact]
    public async Task CreateAsync_queries_identical_normalized_currency_codes_once()
    {
        var catalog = new FakeCurrencyCatalog([new("PLN", 2)]);

        var result = await CreateAsync(catalog, " pln ", "PLN");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal("PLN", Assert.Single(Assert.Single(catalog.Requests)));
        Assert.Equal(2, result.Data!.OriginalCurrencyPrecision);
        Assert.Equal(2, result.Data.ThreadCurrencyPrecision);
    }

    [Fact]
    public async Task Catalog_changes_affect_new_expenses_but_do_not_change_existing_allocations()
    {
        var catalog = new FakeCurrencyCatalog([new("PLN", 2)]);
        var originalResult = await CreateAsync(catalog, "PLN", "PLN");
        Assert.True(originalResult.IsSuccess, originalResult.Error?.Message);
        catalog.Currencies = [new("PLN", 0)];
        var newResult = await CreateAsync(catalog, "PLN", "PLN");
        Assert.True(newResult.IsSuccess, newResult.Error?.Message);

        var originalAdd = originalResult.Data!.AddItem("Dinner", 10m, 1m, new EqualSplit(Members));
        var newAdd = newResult.Data!.AddItem("Dinner", 10m, 1m, new EqualSplit(Members));

        Assert.True(originalAdd.IsSuccess, originalAdd.Error?.Message);
        Assert.True(newAdd.IsSuccess, newAdd.Error?.Message);
        Assert.Equal(2, originalResult.Data.OriginalCurrencyPrecision);
        Assert.Equal(0, newResult.Data.OriginalCurrencyPrecision);
        Assert.Equal(new[] { 3.34m, 3.33m, 3.33m },
            Assert.Single(originalResult.Data.Items).Allocations.OrderBy(allocation => allocation.ThreadMemberId)
                .Select(allocation => allocation.AmountOwedOriginalCurrency));
        Assert.Equal(new[] { 4m, 3m, 3m },
            Assert.Single(newResult.Data.Items).Allocations.OrderBy(allocation => allocation.ThreadMemberId)
                .Select(allocation => allocation.AmountOwedOriginalCurrency));
        Assert.Equal(2, catalog.Requests.Count);
    }

    [Theory]
    [InlineData("", "PLN")]
    [InlineData("PLN", "P1N")]
    public async Task CreateAsync_rejects_invalid_currency_code_before_calling_catalog(string originalCode, string threadCode)
    {
        var catalog = new FakeCurrencyCatalog([]);

        var result = await CreateAsync(catalog, originalCode, threadCode);

        Assert.True(result.IsFailure);
        Assert.Null(result.Data);
        Assert.Empty(catalog.Requests);
    }

    [Fact]
    public async Task CreateAsync_propagates_catalog_failure_without_creating_expense()
    {
        var error = new NotFound("The requested currency is unavailable.");
        var catalog = new FakeCurrencyCatalog([])
        {
            Response = ApplicationResult<IReadOnlyList<CurrencyMetadata>>.Failure(error)
        };

        var result = await CreateAsync(catalog, "PLN", "USD");

        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
        Assert.Null(result.Data);
        Assert.Single(catalog.Requests);
    }

    public static TheoryData<CurrencyMetadata[]> InvalidCatalogMetadata => new()
    {
        new CurrencyMetadata[] { new("PLN", 2) },
        new CurrencyMetadata[] { new("PLN", 2), new("PLN", 2) },
        new CurrencyMetadata[] { new("PLN", -1), new("USD", 2) },
        new CurrencyMetadata[] { new("PLN", 2), new("USD", 5) },
        new CurrencyMetadata[] { new("P1N", 2), new("USD", 2) },
        new CurrencyMetadata[] { new("PLN", 2), new("EUR", 2) }
    };

    [Theory]
    [MemberData(nameof(InvalidCatalogMetadata))]
    public async Task CreateAsync_rejects_invalid_catalog_metadata_without_fallback(CurrencyMetadata[] currencies)
    {
        var catalog = new FakeCurrencyCatalog(currencies);

        var result = await CreateAsync(catalog, "PLN", "USD");

        Assert.True(result.IsFailure);
        Assert.IsType<InternalServerError>(result.Error);
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task CreateAsync_passes_cancellation_to_catalog_and_propagates_caller_cancellation()
    {
        using var cancellation = new CancellationTokenSource();
        var catalog = new FakeCurrencyCatalog([])
        {
            OnRequest = (_, token) =>
            {
                Assert.Equal(cancellation.Token, token);
                cancellation.Cancel();
                token.ThrowIfCancellationRequested();
            }
        };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => CreateAsync(catalog, "PLN", "USD", cancellation.Token));
    }

    private static Task<ApplicationResult<Expense>> CreateAsync(
        ICurrencyCatalog catalog, string originalCode, string threadCode, CancellationToken cancellationToken = default) =>
        new ExpenseFactory(catalog).CreateAsync(
            "Weekend trip", originalCode, threadCode, 1m, CreatedAt, Members[0],
            Guid.Parse("00000000-0000-0000-0000-000000000010"), CreatedAt, cancellationToken);

    private sealed class FakeCurrencyCatalog(IReadOnlyList<CurrencyMetadata> currencies) : ICurrencyCatalog
    {
        public IReadOnlyList<CurrencyMetadata> Currencies { get; set; } = currencies;
        public List<string[]> Requests { get; } = [];
        public ApplicationResult<IReadOnlyList<CurrencyMetadata>>? Response { get; init; }
        public Action<IReadOnlyCollection<string>, CancellationToken>? OnRequest { get; init; }

        public Task<ApplicationResult<IReadOnlyList<CurrencyMetadata>>> GetByCodesAsync(
            IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default)
        {
            Requests.Add(codes.ToArray());
            OnRequest?.Invoke(codes, cancellationToken);
            return Task.FromResult(Response ?? ApplicationResult<IReadOnlyList<CurrencyMetadata>>.Success(Currencies));
        }
    }
}
