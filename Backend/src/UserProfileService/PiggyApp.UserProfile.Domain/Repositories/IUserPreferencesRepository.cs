using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Domain.Repositories
{
    public interface IUserPreferencesRepository
    {
        Task<bool> IsUserPreferencesExists(Guid userId, CancellationToken ct = default);
        Task<UserPreferences?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
        Task CreateAsync(UserPreferences preferences, CancellationToken ct = default);
    }
}
