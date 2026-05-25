using Microsoft.EntityFrameworkCore;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;
using PiggyApp.UserProfile.Infrastructure.Persistence;

namespace PiggyApp.UserProfile.Infrastructure.Repositories
{
    internal sealed class LanguagesRepository(UserProfileDbContext dbContext) : ILanguagesRepository
    {
        public async Task<Language?> GetByCodeAsync(string code, CancellationToken cancellationToken) =>
            await dbContext.Languages.FirstOrDefaultAsync(l => l.Code == code, cancellationToken);

        public async Task<Language?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
            await dbContext.Languages.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        public async Task<Language> GetDefaultAsync(CancellationToken cancellationToken)
            => await dbContext.Languages.SingleAsync(l => l.Code == "pl", cancellationToken);
    }
}
