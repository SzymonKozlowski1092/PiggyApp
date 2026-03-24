using Microsoft.EntityFrameworkCore;
using PiggyApp.Domain.Entities;
using PiggyApp.Domain.Repositories;
using PiggyApp.Infrastructure.Persistence;

namespace PiggyApp.Infrastructure.Repository
{
    internal class UserProfilesRepository(PiggyAppDbContext dbContext) : IUserProfilesRepository
    {
        public async Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.UserProfiles.FirstOrDefaultAsync(up => up.UserId == id, ct);
    }
}
