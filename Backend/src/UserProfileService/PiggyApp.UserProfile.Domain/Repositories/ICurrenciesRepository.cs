using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Domain.Repositories
{
    public interface ICurrenciesRepository
    {
        Task<Currency?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Currency> GetDefaultAsync(CancellationToken cancellationToken);
        Task<Currency?> GetByCodeAsync(string code, CancellationToken cancellationToken);
    }
}
