using Microsoft.EntityFrameworkCore;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Identity.Infrastructure.Persistence;

namespace PiggyApp.Identity.Infrastructure.Repository
{
    internal class VerificationCodesRepository(IdentityDbContext dbContext) : IVerificationCodesRepository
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

        public Task<VerificationCode?> GetLatestByUserAndTypeAsync(Guid userId, int typeId, CancellationToken ct) =>
            dbContext.VerificationCodes
                .Include(code => code.Type)
                .Where(code => code.UserId == userId && code.TypeId == typeId)
                .OrderByDescending(code => code.CreatedAt)
                .ThenByDescending(code => code.Id)
                .FirstOrDefaultAsync(ct);

        public async Task CreateAsync(VerificationCode verificationCode, CancellationToken ct) =>
            await dbContext.VerificationCodes.AddAsync(verificationCode, ct);

        public void Remove(VerificationCode verificationCode) => dbContext.VerificationCodes.Remove(verificationCode);
    }
}
