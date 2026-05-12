using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Domain.Repositories
{
    public interface IUserProfilesRepository
    {
        public Task<Profile?> GetByIdAsync(Guid id, CancellationToken ct);
    }
}
