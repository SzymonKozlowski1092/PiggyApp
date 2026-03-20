using PiggyApp.Domain.Entities;

namespace PiggyApp.Domain.Repositories
{
    public interface IPersonsRepository
    {
        Task<Person?> GetByIdAsync(Guid id);
        Task SaveChangesAsync();
    }
}
