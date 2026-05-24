using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Domain.Repositories
{
    public interface IPersonsRepository
    {
        Task<Person?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct = default);
        Task CreateAsync(Person person, CancellationToken ct = default);
    }
}
