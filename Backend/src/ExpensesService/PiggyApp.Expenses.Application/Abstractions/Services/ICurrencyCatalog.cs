using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Application.Currencies.Dtos;

namespace PiggyApp.Expenses.Application.Abstractions.Services
{
    public interface ICurrencyCatalog
    {
        Task<ApplicationResult<IReadOnlyList<CurrencyMetadata>>> GetByCodesAsync(
            IReadOnlyCollection<string> codes,
            CancellationToken cancellationToken = default);
    }
}
