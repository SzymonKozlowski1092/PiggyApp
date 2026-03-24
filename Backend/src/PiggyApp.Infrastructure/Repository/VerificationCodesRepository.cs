using Microsoft.EntityFrameworkCore;
using PiggyApp.Domain.Entities;
using PiggyApp.Domain.Repositories;
using PiggyApp.Infrastructure.Persistence;

namespace PiggyApp.Infrastructure.Repository
{
    internal class VerificationCodesRepository(PiggyAppDbContext dbContext) : IVerificationCodesRepository
    {
        public async Task<VerificationCode?> GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.VerificationCodes.FirstOrDefaultAsync(vc => id == vc.Id, ct);

        public async Task<VerificationCode?> GetActiveByUserAndType(Guid userId, int typeId, CancellationToken ct) =>
            await dbContext.VerificationCodes
                .Include(vc => vc.Type)
                .SingleOrDefaultAsync(vc =>
                    vc.UserId == userId &&
                    vc.TypeId == typeId &&
                    vc.AttemptCount < vc.Type.MaxAttempts &&
                    vc.ExpiresAt > DateTime.UtcNow, ct);

        public async Task CreateAsync(VerificationCode verificationCode, CancellationToken ct) =>
            await dbContext.VerificationCodes.AddAsync(verificationCode, ct);
    }
}
