using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Domain.Repositories;

public interface ISettlementRepository
{
    Task<Settlement?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<Settlement>> GetThreadSettlementsAsync(
        Guid threadId,
        Guid? cursor,
        int count,
        SortDirection sortDirection,
        Guid? threadMemberId,
        CancellationToken ct);
    Task CreateSettlementAsync(Settlement settlement, CancellationToken ct);
}
