using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Domain.Repositories
{
    public interface IThreadTypeRepository
    {
        Task<ThreadType?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ThreadType?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    }
}
