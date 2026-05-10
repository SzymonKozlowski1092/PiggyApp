using Microsoft.EntityFrameworkCore;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Identity.Infrastructure.Persistence;

namespace PiggyApp.Identity.Infrastructure.Repository
{
    internal class UserProfilesRepository(PiggyAppDbContext dbContext) : IUserProfilesRepository
    {
        public async Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.UserProfiles.FirstOrDefaultAsync(up => up.UserId == id, ct);
    }
}
