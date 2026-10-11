using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Requests;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Requests;

namespace PiggyApp.Expenses.Api.Models.Expenses
{
    public sealed record CreateExpenseRequestDto(
        string Name,
        string OriginalCurrencyCode,
        DateTimeOffset ExpenseDate,
        Guid CreatedByThreadMemberId,
        List<UpdateExpensePayerRequestDto>? Payers = null,
        List<UpdateExpenseItemRequest>? Items = null);
}
