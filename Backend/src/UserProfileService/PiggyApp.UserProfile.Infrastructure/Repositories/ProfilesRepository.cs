using Microsoft.EntityFrameworkCore;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;
using PiggyApp.UserProfile.Infrastructure.Persistence;

namespace PiggyApp.UserProfile.Infrastructure.Repositories
{
    internal class ProfilesRepository(UserProfileDbContext dbContext) : IProfilesRepository
    {
        public Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct) =>
            dbContext.Profiles.AnyAsync(p => p.UserId == id, ct);

        public async Task<Profile?> GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.Profiles.FirstOrDefaultAsync(up => up.UserId == id, ct);

        public async Task CreateAsync(Profile profile, CancellationToken ct = default) =>
            await dbContext.Profiles.AddAsync(profile, ct);
    }
}
