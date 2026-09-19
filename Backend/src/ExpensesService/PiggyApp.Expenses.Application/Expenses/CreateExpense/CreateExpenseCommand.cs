using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Application.Expenses.Dtos;

namespace PiggyApp.Expenses.Application.Expenses.CreateExpense
{
    public sealed record CreateExpenseCommand(
        string name,
        string originalCurrencyCode,
        string threadCurrencyCode,
        DateTimeOffset expenseDate,
        Guid createdByThreadMemberId,
        Guid threadId,
        DateTimeOffset? createdAt) : IRequest<ApplicationResult<ExpenseDetailsResponseDto>>;
}
