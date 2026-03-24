using Microsoft.EntityFrameworkCore;
using PiggyApp.Domain.Entities;
using PiggyApp.Domain.Repositories;
using PiggyApp.Infrastructure.Persistence;

namespace PiggyApp.Infrastructure.Repository
{
    internal class UserPreferencesRepository(PiggyAppDbContext dbContext) : IUserPreferencesRepository
    {
        public async Task<UserPreferences?> GetByUserIdAsync(Guid userId, CancellationToken ct) =>
            await dbContext.UserPreferences.FirstOrDefaultAsync(up => up.UserId == userId, ct);
    }
}
