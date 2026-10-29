using PiggyApp.Shared.Abstractions.Services.Currencies.Models;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Shared.Abstractions.Services.Currencies.Services
{
    public interface ICurrencyCatalog
    {
        Task<ApplicationResult<IReadOnlyList<CurrencyMetadata>>> GetByCodesAsync(
            IReadOnlyCollection<string> codes,
            CancellationToken cancellationToken = default);
    }
}
