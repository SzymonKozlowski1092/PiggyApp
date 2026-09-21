using PiggyApp.Backend.Integrations.Currencies.Abstractions.Models;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Backend.Integrations.Currencies.Abstractions.Services
{
    public interface ICurrenciesFxRateService
    {
        /// <summary>Gets the latest published rate: one unit of the source currency in the target currency.</summary>
        Task<ApplicationResult<CurrencyFxRate>> GetCurrencyFxRateAsync(
            string currencyCodeFrom, string currencyCodeTo, CancellationToken ct = default);

        /// <summary>Gets all latest published rates for the given base currency.</summary>
        Task<ApplicationResult<IEnumerable<CurrencyFxRate>>> GetCurrencyFxRatesAsync(string currencyCode, CancellationToken ct = default);
    }
}
