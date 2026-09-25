using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Requests;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Requests;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Expenses.Commands.UpdateExpense
{
    public sealed record UpdateExpenseCommand(
        Guid ThreadId,
        Guid ExpenseId,
        string? Name,
        List<UpdateExpensePayerRequestDto>? Payers,
        List<UpdateExpenseItemRequest>? Items) : IRequest<ApplicationResult<ExpenseDetailsResponseDto>>;
}
