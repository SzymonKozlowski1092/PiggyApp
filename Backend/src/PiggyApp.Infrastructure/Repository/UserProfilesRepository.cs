using PiggyApp.Domain.Entities;
using PiggyApp.Domain.Repositories;
using PiggyApp.Infrastructure.Persistence;

namespace PiggyApp.Infrastructure.Repository
{
    internal class UserProfilesRepository(PiggyAppDbContext dbContext) : IUserProfilesRepository
    {
        public async Task<UserProfile?> GetByIdAsync(Guid id) =>
            dbContext.UserProfiles.FirstOrDefault(up => up.UserId == id);

        public async Task SaveChangesAsync() =>
            await dbContext.SaveChangesAsync();
    }
}
