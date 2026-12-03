using Microsoft.EntityFrameworkCore;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;
using PiggyApp.UserProfile.Infrastructure.Persistence;

namespace PiggyApp.UserProfile.Infrastructure.Repositories
{
    internal class UserPreferencesRepository(UserProfileDbContext dbContext) : IUserPreferencesRepository
    {
        public async Task<bool> IsUserPreferencesExists(Guid userId, CancellationToken ct = default) =>
            await dbContext.UserPreferences.AnyAsync(up => up.UserId == userId, ct);

        public async Task<UserPreferences?> GetByUserIdAsync(Guid userId, CancellationToken ct) =>
            await dbContext.UserPreferences.FirstOrDefaultAsync(up => up.UserId == userId, ct);

        public async Task CreateAsync(UserPreferences preferences, CancellationToken ct = default) =>
            await dbContext.UserPreferences.AddAsync(preferences, ct);
    }
}
