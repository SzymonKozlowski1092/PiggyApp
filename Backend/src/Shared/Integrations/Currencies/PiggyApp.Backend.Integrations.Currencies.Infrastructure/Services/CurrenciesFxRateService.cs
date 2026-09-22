using PiggyApp.Backend.Integrations.Currencies.Abstractions.Models;
using PiggyApp.Backend.Integrations.Currencies.Abstractions.Services;
using PiggyApp.Backend.Integrations.Currencies.Infrastructure.Models;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using System.Net.Http.Json;

namespace PiggyApp.Backend.Integrations.Currencies.Infrastructure.Services
{
    public sealed class CurrenciesFxRateService(
        HttpClient httpClient, 
        IDateTimeProvider dateTimeProvider) : ICurrenciesFxRateService
    {
        public async Task<ApplicationResult<CurrencyFxRate>> GetCurrencyFxRateAsync(
            string currencyCodeFrom, string currencyCodeTo, CancellationToken ct = default)
        {
            var now = dateTimeProvider.UtcNow;

            var baseCurrencyNormalizationResult = NormalizeCurrencyCode(currencyCodeFrom, nameof(currencyCodeFrom));
            if(baseCurrencyNormalizationResult.IsFailure)
                return ApplicationResult<CurrencyFxRate>.Failure(baseCurrencyNormalizationResult.Error!);

            var quoteCurrencyNormalizationResult = NormalizeCurrencyCode(currencyCodeTo, nameof(currencyCodeTo));
            if(quoteCurrencyNormalizationResult.IsFailure)
                return ApplicationResult<CurrencyFxRate>.Failure(quoteCurrencyNormalizationResult.Error!);

            if(baseCurrencyNormalizationResult.Data == quoteCurrencyNormalizationResult.Data)
            {
                return ApplicationResult<CurrencyFxRate>.Success(
                    new CurrencyFxRate(baseCurrencyNormalizationResult.Data!, quoteCurrencyNormalizationResult.Data!, 1m)
                    {
                        Date = new DateOnly(now.Year, now.Month, now.Day)
                    });
            }

            var response = await httpClient.GetFromJsonAsync<FrankfurterRateResponse>(
                $"rate/{baseCurrencyNormalizationResult.Data}/{quoteCurrencyNormalizationResult.Data}", ct).ConfigureAwait(false);

            if (response is null)
                return ApplicationResult<CurrencyFxRate>.Failure(
                    new BadGateway("Frankfurter returned a null exchange rate response."));

            var mapRateResult = MapRate(response, baseCurrencyNormalizationResult.Data!, quoteCurrencyNormalizationResult.Data!);
            if (mapRateResult.IsFailure)
                return ApplicationResult<CurrencyFxRate>.Failure(mapRateResult.Error!);

            return ApplicationResult<CurrencyFxRate>.Success(mapRateResult.Data!);
        }

        public async Task<ApplicationResult<IEnumerable<CurrencyFxRate>>> GetCurrencyFxRatesAsync(
            string currencyCode, CancellationToken ct = default)
        {
            var baseCurrencyNormalizationResult = NormalizeCurrencyCode(currencyCode, nameof(currencyCode));
            if(baseCurrencyNormalizationResult.IsFailure)
                return ApplicationResult<IEnumerable<CurrencyFxRate>>.Failure(baseCurrencyNormalizationResult.Error!);

            var response = await httpClient.GetFromJsonAsync<FrankfurterRateResponse?[]>(
                $"rates?base={baseCurrencyNormalizationResult.Data}", ct).ConfigureAwait(false);
            if (response is null)
                return ApplicationResult<IEnumerable<CurrencyFxRate>>.Failure(
                    new BadGateway("Frankfurter returned a null exchange rates response."));

            if (response.Length == 0)
                return ApplicationResult<IEnumerable<CurrencyFxRate>>.Failure(
                    new BadGateway("Frankfurter returned no exchange rates."));

            var quotes = new HashSet<string>(StringComparer.Ordinal);
            var rates = new List<CurrencyFxRate>(response.Length);
            foreach (var rate in response)
            {
                var mappedRateResult = MapRate(rate, baseCurrencyNormalizationResult.Data!);
                 if (mappedRateResult.IsFailure)
                    return ApplicationResult<IEnumerable<CurrencyFxRate>>.Failure(mappedRateResult.Error!);

                if (!quotes.Add(mappedRateResult.Data!.CurrencyIsoCodeTo))
                    return ApplicationResult<IEnumerable<CurrencyFxRate>>.Failure(
                        new BadGateway("Frankfurter returned duplicate quote currencies."));

                rates.Add(mappedRateResult.Data!);
            }

            return ApplicationResult<IEnumerable<CurrencyFxRate>>.Success(rates.AsReadOnly());
        }

        private static bool IsCurrencyCode(string? code) => code is not null && CurrencyCode.Create(code).IsSuccess;

        private static ApplicationResult<string> NormalizeCurrencyCode(string currencyCode, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                return ApplicationResult<string>.Failure(
                    new BadRequest($"Currency code: {parameterName} cannot be empty or whitespace."));
            }

            var trimmedCode = currencyCode.Trim();
            if (!IsCurrencyCode(trimmedCode))
            {
                return ApplicationResult<string>.Failure(
                    new BadRequest($"Invalid currency code '{currencyCode}'. Must be a valid ISO 4217 code."));
            }

            return ApplicationResult<string>.Success(trimmedCode.ToUpperInvariant());
        }

        private static ApplicationResult<CurrencyFxRate> MapRate(
            FrankfurterRateResponse? response, string expectedBase, string? expectedQuote = null)
        {
            if (response is null
                || !IsCurrencyCode(response.Base)
                || !IsCurrencyCode(response.Quote)
                || !string.Equals(response.Base, expectedBase, StringComparison.OrdinalIgnoreCase)
                || (expectedQuote is not null
                    && !string.Equals(response.Quote, expectedQuote, StringComparison.OrdinalIgnoreCase))
                || response.Date == default
                || response.Rate <= 0
                || (string.Equals(response.Base, response.Quote, StringComparison.OrdinalIgnoreCase)
                    && response.Rate != 1m))
            {
                return ApplicationResult<CurrencyFxRate>.Failure(
                    new BadGateway("Frankfurter returned an invalid or mismatched exchange rate."));
            }

            return ApplicationResult<CurrencyFxRate>.Success(
                new CurrencyFxRate(expectedBase, response.Quote!.ToUpperInvariant(), response.Rate)
            {
                Date = response.Date
            });
        }
    }
}
