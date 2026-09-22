using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Infrastructure.Persistance;

namespace PiggyApp.Expenses.Infrastructure.Repositories;

internal class SettlementRepository(ExpensesDbContext dbContext) : ISettlementRepository
{
    public async Task CreateSettlementAsync(Settlement settlement, CancellationToken ct) =>
        await dbContext.Settlements.AddAsync(settlement, ct);

}