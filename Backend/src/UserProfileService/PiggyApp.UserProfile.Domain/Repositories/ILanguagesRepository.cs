using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Domain.Repositories
{
    public interface ILanguagesRepository
    {
        Task<Language?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Language> GetDefaultAsync(CancellationToken cancellationToken);
        Task<Language?> GetByCodeAsync(string code, CancellationToken cancellationToken);
    }
}
