using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Domain.Repositories
{
    public interface IVerificationCodesRepository
    {
        Task<VerificationCode?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<VerificationCode?> GetActiveByUserAndType(Guid userId, int typeId, CancellationToken ct = default);
        Task<VerificationCode?> GetLatestByUserAndTypeAsync(Guid userId, int typeId, CancellationToken ct = default);

        Task CreateAsync(VerificationCode verificationCode, CancellationToken ct = default);
        void Remove(VerificationCode verificationCode);
    }
}
