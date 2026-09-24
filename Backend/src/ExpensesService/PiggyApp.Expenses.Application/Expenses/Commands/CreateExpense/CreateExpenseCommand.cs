using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Expenses.Commands.CreateExpense
{
    public sealed record CreateExpenseCommand(
        string Name,
        string OriginalCurrencyCode,
        DateTimeOffset ExpenseDate,
        Guid CreatedByThreadMemberId,
        Guid ThreadId,
        DateTimeOffset? CreatedAt) : IRequest<ApplicationResult<ExpenseDetailsResponseDto>>;
}
