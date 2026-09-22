using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Application.Expenses.Dtos;

namespace PiggyApp.Expenses.Application.Expenses.CreateExpense
{
    public sealed record CreateExpenseCommand(
        string Name,
        string OriginalCurrencyCode,
        string ThreadCurrencyCode,
        DateTimeOffset ExpenseDate,
        Guid CreatedByThreadMemberId,
        Guid ThreadId,
        DateTimeOffset? CreatedAt) : IRequest<ApplicationResult<ExpenseDetailsResponseDto>>;
}
