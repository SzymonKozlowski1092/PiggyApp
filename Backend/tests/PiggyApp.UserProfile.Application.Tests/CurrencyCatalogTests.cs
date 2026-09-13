using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.UserProfile.Application.Currencies.Dtos;
using PiggyApp.UserProfile.Application.Currencies.Queries.GetCurrencies;
using PiggyApp.UserProfile.Application.Extensions;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;

namespace PiggyApp.UserProfile.Application.Tests;

public sealed class CurrencyCatalogTests
{
    [Fact]
    public async Task EmptyFilterReturnsCompleteCatalogInCodeOrderWithStoredPrecision()
    {
        var repository = new CurrencyRepositoryStub(
            Currency.CreateSeed(1, "PLN", "Polish złoty", "zł", 2),
            Currency.CreateSeed(6, "KWD", "Kuwaiti dinar", null, 3),
            Currency.CreateSeed(5, "JPY", "Japanese Yen", "¥", 0));
        using var services = BuildServices(repository);

        var result = await services.GetRequiredService<IMediator>().Send(new GetCurrenciesQuery());

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(["JPY", "KWD", "PLN"], result.Data!.Select(currency => currency.Code));
        Assert.Equal([0, 3, 2], result.Data.Select(currency => currency.Precision));
        Assert.Equal("Kuwaiti dinar", result.Data[1].Name);
        Assert.Null(result.Data[1].Symbol);
        Assert.Equal(1, repository.GetAllCalls);
        Assert.Null(repository.RequestedCodes);
    }

    [Fact]
    public async Task FilterNormalizesAndDeduplicatesCodesAndPreservesCancellationToken()
    {
        var repository = new CurrencyRepositoryStub(
            Currency.CreateSeed(1, "PLN", "Polish złoty", "zł", 2),
            Currency.CreateSeed(2, "USD", "US Dollar", "$", 2),
            Currency.CreateSeed(5, "JPY", "Japanese Yen", "¥", 0));
        using var services = BuildServices(repository);
        using var cancellation = new CancellationTokenSource();

        var result = await services.GetRequiredService<IMediator>().Send(
            new GetCurrenciesQuery([" pln ", "JPY", "PLN"]), cancellation.Token);

        Assert.True(result.IsSuccess);
        Assert.Equal(["JPY", "PLN"], result.Data!.Select(currency => currency.Code));
        Assert.Equal(["JPY", "PLN"], repository.RequestedCodes!.Order());
        Assert.Equal(cancellation.Token, repository.LastCancellationToken);
        Assert.Equal(0, repository.GetAllCalls);
    }

    [Fact]
    public async Task MissingCodeFailsInsteadOfReturningPartialCatalogOrFallback()
    {
        var repository = new CurrencyRepositoryStub(Currency.CreateSeed(1, "PLN", "Polish złoty", "zł", 2));
        using var services = BuildServices(repository);

        var result = await services.GetRequiredService<IMediator>().Send(new GetCurrenciesQuery(["PLN", "USD"]));

        Assert.True(result.IsFailure);
        Assert.Equal(404, result.Error!.Status);
        Assert.Contains("USD", result.Error.Message);
        Assert.Null(result.Data);
        Assert.Equal(0, repository.GetAllCalls);
    }

    [Theory]
    [InlineData("")]
    [InlineData("US")]
    [InlineData("US1")]
    public async Task MalformedCodeFailsBeforeReadingCatalog(string code)
    {
        var repository = new CurrencyRepositoryStub();
        using var services = BuildServices(repository);

        var result = await services.GetRequiredService<IMediator>().Send(new GetCurrenciesQuery([code]));

        Assert.True(result.IsFailure);
        Assert.Equal(422, result.Error!.Status);
        Assert.Equal(0, repository.GetAllCalls);
        Assert.Null(repository.RequestedCodes);
    }

    [Fact]
    public async Task CancellationIsNotConvertedIntoACatalogResponse()
    {
        var repository = new CurrencyRepositoryStub();
        using var services = BuildServices(repository);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            services.GetRequiredService<IMediator>().Send(new GetCurrenciesQuery(), cancellation.Token));
    }

    [Fact]
    public void PreferencesCurrencyMappingIncludesStoredPrecision()
    {
        using var services = BuildServices(new CurrencyRepositoryStub());
        var currency = Currency.CreateSeed(6, "KWD", "Kuwaiti dinar", null, 3);

        var result = services.GetRequiredService<AutoMapper.IMapper>().Map<CurrencyPreviewResponseDto>(currency);

        Assert.Equal(6, result.Id);
        Assert.Equal("KWD", result.Code);
        Assert.Equal(3, result.Precision);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void CurrencyRejectsPrecisionOutsideSupportedStorageRange(int precision)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Currency.CreateSeed(1, "PLN", "Polish złoty", "zł", precision));
    }

    private static ServiceProvider BuildServices(ICurrenciesRepository repository)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication();
        services.AddSingleton(repository);
        return services.BuildServiceProvider();
    }

    private sealed class CurrencyRepositoryStub(params Currency[] currencies) : ICurrenciesRepository
    {
        public int GetAllCalls { get; private set; }
        public string[]? RequestedCodes { get; private set; }
        public CancellationToken LastCancellationToken { get; private set; }

        public Task<IReadOnlyList<Currency>> GetAllAsync(CancellationToken cancellationToken)
        {
            GetAllCalls++;
            LastCancellationToken = cancellationToken;
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<IReadOnlyList<Currency>>(currencies);
        }

        public Task<IReadOnlyList<Currency>> GetByCodesAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken)
        {
            RequestedCodes = codes.ToArray();
            LastCancellationToken = cancellationToken;
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<IReadOnlyList<Currency>>(currencies.Where(currency => codes.Contains(currency.Code)).ToArray());
        }

        public Task<Currency?> GetByIdAsync(int id, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<Currency> GetDefaultAsync(CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<Currency?> GetByCodeAsync(string code, CancellationToken cancellationToken) => throw new NotSupportedException();
    }
}
