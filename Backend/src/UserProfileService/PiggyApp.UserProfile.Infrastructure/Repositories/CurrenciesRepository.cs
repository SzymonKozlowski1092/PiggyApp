using Microsoft.EntityFrameworkCore;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;
using PiggyApp.UserProfile.Infrastructure.Persistence;

namespace PiggyApp.UserProfile.Infrastructure.Repositories
{
    internal sealed class CurrenciesRepository(
        UserProfileDbContext dbContext) : ICurrenciesRepository
    {
        public async Task<IReadOnlyList<Currency>> GetAllAsync(CancellationToken cancellationToken) =>
            await dbContext.Currencies.AsNoTracking()
                .OrderBy(currency => currency.Code)
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Currency>> GetByCodesAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken) =>
            await dbContext.Currencies.AsNoTracking()
                .Where(currency => codes.Contains(currency.Code))
                .OrderBy(currency => currency.Code)
                .ToListAsync(cancellationToken);

        public async Task<Currency?> GetByCodeAsync(string code, CancellationToken cancellationToken) =>
            await dbContext.Currencies.FirstOrDefaultAsync(c => c.Code == code, cancellationToken);

        public async Task<Currency?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
            await dbContext.Currencies.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        public async Task<Currency> GetDefaultAsync(CancellationToken cancellationToken) =>
            await dbContext.Currencies.SingleAsync(c => c.Code == "PLN", cancellationToken);
    }
}
