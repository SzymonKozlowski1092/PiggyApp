using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Domain.Repositories
{
    public interface IUserProfilesRepository
    {
        Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken ct = default);
    }
}
