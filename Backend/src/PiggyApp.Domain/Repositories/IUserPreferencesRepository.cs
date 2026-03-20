using PiggyApp.Domain.Entities;

namespace PiggyApp.Domain.Repositories
{
    public interface IUserPreferencesRepository
    {
        Task<UserPreferences?> GetByUserIdAsync(Guid userId);
        Task SaveChangesAsync();
    }
}
