using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Requests;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Requests;

namespace PiggyApp.Expenses.Api.Models.Expenses
{
    public sealed record ExpensePatchRequestDto(
        string? Name,
        List<UpdateExpensePayerRequestDto>? Payers,
        List<UpdateExpenseItemRequest>? Items);
}
