using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Domain.Repositories
{
    public interface IContactThreadRepository
    {
        Task<ContactThread?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<ContactThread?> GetByUsersAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken = default);
        Task CreateAsync(ContactThread contactThread, CancellationToken cancellationToken = default);
    }
}
