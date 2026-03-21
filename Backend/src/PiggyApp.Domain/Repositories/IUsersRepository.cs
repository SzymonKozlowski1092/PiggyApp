using PiggyApp.Domain.Entities;

namespace PiggyApp.Domain.Repositories
{
    public interface IUsersRepository
    {
        Task<User?> GetByIdAsync(Guid id);
        Task<User?> GetByEmailAsync(string email);

        Task<Guid> CreateAsync(User user);

        Task<bool> ExistsByEmailAsync(string email);

        Task SaveChangesAsync();
    }
}
