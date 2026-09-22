using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Domain.Repositories;

public interface ISettlementRepository
{
    Task CreateSettlementAsync(Settlement settlement, CancellationToken ct);
}