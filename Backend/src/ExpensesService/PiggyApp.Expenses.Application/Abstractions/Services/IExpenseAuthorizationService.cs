using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Application.Abstractions.Services
{
    public interface IExpenseAuthorizationService
    {
        bool CanUserModifyExpense(Expense expense, Guid threadMemberId);
    }
}
