using Microsoft.EntityFrameworkCore;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Identity.Infrastructure.Persistence;

namespace PiggyApp.Identity.Infrastructure.Repository
{
    internal class UserPreferencesRepository(PiggyAppDbContext dbContext) : IUserPreferencesRepository
    {
        public async Task<UserPreferences?> GetByUserIdAsync(Guid userId, CancellationToken ct) =>
            await dbContext.UserPreferences.FirstOrDefaultAsync(up => up.UserId == userId, ct);
    }
}
