using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Domain.Repositories
{
    public interface IExpenseRepository
    {
        Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct);
        Task CreateAsync(Expense expense, CancellationToken ct);
    }
}
