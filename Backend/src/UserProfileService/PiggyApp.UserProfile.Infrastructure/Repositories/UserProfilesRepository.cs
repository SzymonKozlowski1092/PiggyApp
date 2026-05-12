using Microsoft.EntityFrameworkCore;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;
using PiggyApp.UserProfile.Infrastructure.Persistence;

namespace PiggyApp.Identity.Infrastructure.Repository
{
    internal class UserProfilesRepository(UserProfileDbContext dbContext) : IUserProfilesRepository
    {
        public async Task<Profile?> GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.Profiles.FirstOrDefaultAsync(up => up.UserId == id, ct);
    }
}
