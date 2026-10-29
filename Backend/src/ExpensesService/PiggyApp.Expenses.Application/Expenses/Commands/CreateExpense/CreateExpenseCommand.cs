using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Requests;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Requests;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Expenses.Commands.CreateExpense
{
    public sealed record CreateExpenseCommand(
        string Name,
        string OriginalCurrencyCode,
        DateTimeOffset ExpenseDate,
        Guid CreatedByThreadMemberId,
        Guid ThreadId,
        List<UpdateExpensePayerRequestDto>? Payers = null,
        List<UpdateExpenseItemRequest>? Items = null) : IRequest<ApplicationResult<ExpenseDetailsResponseDto>>;
}
