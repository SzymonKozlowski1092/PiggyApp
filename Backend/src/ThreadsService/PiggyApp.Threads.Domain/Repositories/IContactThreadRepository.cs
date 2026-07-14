using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Domain.Repositories
{
    public interface IContactThreadRepository
    {
        Task CreateAsync(ContactThread contactThread, CancellationToken cancellationToken = default);
    }
}
