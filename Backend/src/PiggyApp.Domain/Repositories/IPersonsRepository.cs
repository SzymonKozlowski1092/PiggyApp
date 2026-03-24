using PiggyApp.Domain.Entities;

namespace PiggyApp.Domain.Repositories
{
    public interface IPersonsRepository
    {
        Task<Person?> GetByIdAsync(Guid id, CancellationToken ct = default);
    }
}
