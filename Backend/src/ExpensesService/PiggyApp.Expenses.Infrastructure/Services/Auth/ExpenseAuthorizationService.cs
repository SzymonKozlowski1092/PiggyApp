using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Infrastructure.Services.Auth
{
    internal class ExpenseAuthorizationService : IExpenseAuthorizationService
    {
        public bool CanUserModifyExpense(Expense expense, Guid threadMemberId) =>
            expense.CreatedByThreadMemberId == threadMemberId ||
            expense.Payers.Any(payer => payer.ThreadMemberId == threadMemberId);
    }
}
