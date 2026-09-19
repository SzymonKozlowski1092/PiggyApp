using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Infrastructure.Persistance;

namespace PiggyApp.Expenses.Infrastructure.Repositories
{
    internal sealed class ExpenseRepository(ExpensesDbContext dbContext) : IExpenseRepository
    {
        Task<Expense?> IExpenseRepository.GetByIdAsync(Guid id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task CreateAsync(Expense expense, CancellationToken ct) =>
            await dbContext.Expenses.AddAsync(expense, ct);
    }
}
