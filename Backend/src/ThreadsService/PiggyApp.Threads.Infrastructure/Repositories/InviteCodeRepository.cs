using Microsoft.EntityFrameworkCore;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Domain.ValueObjects;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Repositories
{
    internal sealed class InviteCodeRepository(ThreadsDbContext dbContext) : IInviteCodeRepository
    {
        public async Task<InviteCode?> GetByCodeAsync(InviteCodeValue code, CancellationToken ct = default) =>
            await dbContext.InviteCodes
            .Include(x => x.ThreadType)
            .Where(ic => ic.Code == code)
            .OrderByDescending(ic => ic.CreatedAt)
            .FirstOrDefaultAsync(ct);

        public async Task<InviteCode?> GetActiveByGroupThreadIdAsync(Guid groupThreadId, CancellationToken ct = default, DateTimeOffset? now = null)
        {
            var effectiveNow = now ?? DateTimeOffset.UtcNow;

            if (!await dbContext.GroupThreads.AnyAsync(groupThread => groupThread.Id == groupThreadId && groupThread.DeletedAt == null, ct))
            {
                return null;
            }

            return await dbContext.InviteCodes
                .SingleOrDefaultAsync(ic =>
                    ic.GroupThreadId == groupThreadId &&
                    ic.RevokedAt == null &&
                    ic.ExpiresAt > effectiveNow &&
                    ic.UsesCount < ic.MaxUses,
                    ct);
        }

        public async Task<InviteCode?> GetActiveContactByCreatorIdAsync(
            Guid creatorId,
            CancellationToken ct = default,
            DateTimeOffset? now = null)
        {
            var effectiveNow = now ?? DateTimeOffset.UtcNow;

            return await dbContext.InviteCodes
                .SingleOrDefaultAsync(inviteCode =>
                    inviteCode.ThreadTypeId == ThreadTypeConstants.ContactId &&
                    inviteCode.CreatedByProfileId == creatorId &&
                    inviteCode.RevokedAt == null &&
                    inviteCode.ExpiresAt > effectiveNow &&
                    inviteCode.UsesCount < inviteCode.MaxUses,
                    ct);
        }
            

        public async Task CreateAsync(InviteCode inviteCode, CancellationToken ct = default) =>
            await dbContext.InviteCodes.AddAsync(inviteCode, ct);
    }
}
