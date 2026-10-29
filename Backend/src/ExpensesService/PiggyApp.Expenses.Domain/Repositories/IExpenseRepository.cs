using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Shared.Utils.Domain.Constants;

namespace PiggyApp.Expenses.Domain.Repositories
{
    public interface IExpenseRepository
    {
        Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<IEnumerable<Expense>> GetThreadExpensesAsync(
            Guid threadId,
            Guid? cursor,
            int count,
            SortDirection sortDirection,
            CancellationToken ct);
        Task CreateAsync(Expense expense, CancellationToken ct);
    }
}
