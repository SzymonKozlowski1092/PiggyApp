using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Domain.Repositories
{
    public interface IProfilesRepository
    {
        Task<Profile?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct = default);
        Task CreateAsync(Profile profile, CancellationToken ct = default);
    }
}
