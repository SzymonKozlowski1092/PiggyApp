using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Repositories
{
    public interface IInviteCodeRepository
    {
        Task<InviteCode?> GetByCodeAsync(InviteCodeValue code, CancellationToken ct = default);
        Task<InviteCode?> GetActiveByGroupThreadIdAsync(Guid groupThreadId, CancellationToken ct = default, DateTimeOffset? now = null);
        Task<InviteCode?> GetActiveContactByCreatorIdAsync(Guid creatorId, CancellationToken ct = default, DateTimeOffset? now = null);
        Task CreateAsync(InviteCode inviteCode, CancellationToken ct = default);
    }
}
