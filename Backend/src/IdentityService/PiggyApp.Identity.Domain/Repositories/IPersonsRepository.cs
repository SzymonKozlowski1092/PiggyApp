using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Domain.Repositories
{
    public interface IPersonsRepository
    {
        Task<Person?> GetByIdAsync(Guid id, CancellationToken ct = default);
    }
}
