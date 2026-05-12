using Microsoft.EntityFrameworkCore;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;
using PiggyApp.UserProfile.Infrastructure.Persistence;

namespace PiggyApp.Identity.Infrastructure.Repository
{
    internal class UserPreferencesRepository(UserProfileDbContext dbContext) : IUserPreferencesRepository
    {
        public async Task<UserPreferences?> GetByUserIdAsync(Guid userId, CancellationToken ct) =>
            await dbContext.UserPreferences.FirstOrDefaultAsync(up => up.UserId == userId, ct);
    }
}
