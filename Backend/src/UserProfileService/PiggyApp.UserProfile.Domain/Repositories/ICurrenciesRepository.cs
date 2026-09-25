using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Domain.Repositories
{
    public interface ICurrenciesRepository
    {
        Task<IReadOnlyList<Currency>> GetAllAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<Currency>> GetByCodesAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken);
        Task<Currency?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Currency> GetDefaultAsync(CancellationToken cancellationToken);
        Task<Currency?> GetByCodeAsync(string code, CancellationToken cancellationToken);
    }
}
