using PiggyApp.Domain.Entities;

namespace PiggyApp.Domain.Repositories
{
    public interface IUserProfilesRepository
    {
        Task<UserProfile?> GetByIdAsync(Guid id);
        Task SaveChangesAsync();
    }
}
