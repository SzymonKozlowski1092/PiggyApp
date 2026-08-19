using MediatR;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Expenses.Application.Expenses.CreateExpense
{
    public sealed record CreateExpenseCommand() : IRequest<ApplicationResult<ExpenseDetailsDto>>;
}
