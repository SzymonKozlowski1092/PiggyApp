using PiggyApp.Expenses.Domain.Models;

namespace PiggyApp.Expenses.Domain.Services
{
    public interface IBalanceCalculator
    {
        Task<IReadOnlyList<ThreadMemberBalance>> GetThreadBalancesAsync(
            Guid threadId,
            CancellationToken ct = default);
    }
}
