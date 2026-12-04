using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Domain.Repositories
{
    public interface IUsersRepository
    {
        Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<User?> GetSnapshotByIdAsync(Guid id, CancellationToken ct = default);
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<Guid?> GetIdByEmailAsync(string email, CancellationToken ct = default);

        Task<Guid> CreateAsync(User user, CancellationToken ct = default);

        Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    }
}
