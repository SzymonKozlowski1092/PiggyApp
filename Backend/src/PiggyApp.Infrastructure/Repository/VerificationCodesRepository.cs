using Microsoft.EntityFrameworkCore;
using PiggyApp.Domain.Entities;
using PiggyApp.Domain.Repositories;
using PiggyApp.Infrastructure.Persistence;

namespace PiggyApp.Infrastructure.Repository
{
    internal class VerificationCodesRepository(PiggyAppDbContext dbContext) : IVerificationCodesRepository
    {
        public async Task<VerificationCode?> GetByIdAsync(Guid id) =>
            await dbContext.VerificationCodes.FirstOrDefaultAsync(vc => id == vc.Id);

        public async Task<VerificationCode?> GetActiveByUserAndType(Guid userId, int typeId) =>
            await dbContext.VerificationCodes
                .Include(vc => vc.Type)
                .SingleOrDefaultAsync(vc =>
                    vc.UserId == userId &&
                    vc.TypeId == typeId &&
                    vc.AttemptCount < vc.Type.MaxAttempts &&
                    vc.ExpiresAt > DateTime.UtcNow);

        public async Task CreateAsync(VerificationCode verificationCode) =>
            await dbContext.VerificationCodes.AddAsync(verificationCode);

        public async Task SaveChangesAsync() =>
            await dbContext.SaveChangesAsync();

    }
}
