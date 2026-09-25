using PiggyApp.Threads.Domain.Constants;
using DomainThread = PiggyApp.Threads.Domain.Entities.Thread;

namespace PiggyApp.Threads.Domain.Repositories
{
    public interface IThreadRepository
    {
        Task<DomainThread?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<DomainThread?> GetByIdWithMembersAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<DomainThread?> GetByIdWithAllMembersAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<(IEnumerable<DomainThread> Threads, int TotalCount)> GetAllUserMatchingAsync(
            Guid userId,
            string? searchPhrase,
            int pageSize,
            int pageNumber,
            ThreadTypeFilter? threadType,
            CancellationToken cancellationToken = default);
    }
}
