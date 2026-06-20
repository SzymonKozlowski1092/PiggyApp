using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Domain.Repositories
{
    public interface IGroupThreadRepository
    {
        Task<GroupThread?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<GroupThread?> GetByIdWithMembersAsync(Guid id, CancellationToken cancellationToken = default);
        Task CreateAsync(GroupThread groupThread, CancellationToken cancellationToken = default);
    }
}
