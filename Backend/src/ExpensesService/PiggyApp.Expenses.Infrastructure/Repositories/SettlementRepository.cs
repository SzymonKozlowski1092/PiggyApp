using Microsoft.EntityFrameworkCore;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Infrastructure.Persistance;

namespace PiggyApp.Expenses.Infrastructure.Repositories;

internal class SettlementRepository(ExpensesDbContext dbContext) : ISettlementRepository
{
    public async Task<Settlement?> GetByIdAsync(Guid id, CancellationToken ct) =>
        await dbContext.Settlements
            .AsNoTracking()
            .FirstOrDefaultAsync(settlement => settlement.Id == id && settlement.DeletedAt == null, ct);

    public async Task<IEnumerable<Settlement>> GetThreadSettlementsAsync(
        Guid threadId,
        Guid? cursor,
        int count,
        SortDirection sortDirection,
        Guid? threadMemberId,
        CancellationToken ct)
    {
        var query = dbContext.Settlements
            .AsNoTracking()
            .Where(settlement => settlement.ThreadId == threadId && settlement.DeletedAt == null);

        if (threadMemberId.HasValue)
        {
            query = query.Where(settlement =>
                settlement.FromThreadMemberId == threadMemberId.Value ||
                settlement.ToThreadMemberId == threadMemberId.Value);
        }

        if (cursor.HasValue)
        {
            var cursorSettlement = await dbContext.Settlements
                .AsNoTracking()
                .Where(settlement => settlement.ThreadId == threadId && settlement.Id == cursor.Value)
                .Select(settlement => new { settlement.Id, settlement.CreatedAt })
                .FirstOrDefaultAsync(ct);

            if (cursorSettlement is null)
                return [];

            query = sortDirection == SortDirection.Ascending
                ? query.Where(settlement => settlement.CreatedAt > cursorSettlement.CreatedAt ||
                    (settlement.CreatedAt == cursorSettlement.CreatedAt && settlement.Id.CompareTo(cursorSettlement.Id) > 0))
                : query.Where(settlement => settlement.CreatedAt < cursorSettlement.CreatedAt ||
                    (settlement.CreatedAt == cursorSettlement.CreatedAt && settlement.Id.CompareTo(cursorSettlement.Id) < 0));
        }

        var orderedQuery = sortDirection == SortDirection.Ascending
            ? query.OrderBy(settlement => settlement.CreatedAt).ThenBy(settlement => settlement.Id)
            : query.OrderByDescending(settlement => settlement.CreatedAt).ThenByDescending(settlement => settlement.Id);

        return await orderedQuery.Take(count).ToListAsync(ct);
    }

    public async Task CreateSettlementAsync(Settlement settlement, CancellationToken ct) =>
        await dbContext.Settlements.AddAsync(settlement, ct);
}
