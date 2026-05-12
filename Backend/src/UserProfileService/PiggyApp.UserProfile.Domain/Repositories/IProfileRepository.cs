using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Domain.Repositories
{
    public interface IProfileRepository
    {
        Task<Profile?> GetByIdAsync(Guid id, CancellationToken ct = default);
    }
}
