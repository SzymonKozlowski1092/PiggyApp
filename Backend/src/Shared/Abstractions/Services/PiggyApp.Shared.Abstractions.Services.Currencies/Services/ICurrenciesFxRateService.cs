using PiggyApp.Shared.Abstractions.Services.Currencies.Models;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Shared.Abstractions.Services.Currencies.Services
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
