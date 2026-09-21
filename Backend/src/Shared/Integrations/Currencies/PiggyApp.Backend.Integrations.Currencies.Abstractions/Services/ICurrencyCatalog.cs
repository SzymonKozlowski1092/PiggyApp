using PiggyApp.Backend.Integrations.Currencies.Abstractions.Models;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Backend.Integrations.Currencies.Abstractions.Services
{
    public interface ICurrencyCatalog
    {
        Task<ApplicationResult<IReadOnlyList<CurrencyMetadata>>> GetByCodesAsync(
            IReadOnlyCollection<string> codes,
            CancellationToken cancellationToken = default);
    }
}
