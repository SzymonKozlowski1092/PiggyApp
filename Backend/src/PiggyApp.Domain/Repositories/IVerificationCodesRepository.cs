using PiggyApp.Domain.Entities;

namespace PiggyApp.Domain.Repositories
{
    public interface IVerificationCodesRepository
    {
        Task<VerificationCode?> GetByIdAsync(Guid id);
        Task<VerificationCode?> GetByUserAndType(Guid userId, int typeId);

        Task CreateAsync(VerificationCode verificationCode);

        Task SaveChangesAsync();
    }
}
