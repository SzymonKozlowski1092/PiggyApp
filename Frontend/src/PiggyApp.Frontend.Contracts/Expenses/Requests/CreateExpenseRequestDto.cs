namespace PiggyApp.Frontend.Contracts.Expenses.Requests;

public sealed record CreateExpenseRequestDto(
    string Name, string OriginalCurrencyCode, DateTimeOffset ExpenseDate,
    Guid CreatedByThreadMemberId, List<UpdateExpensePayerRequestDto>? Payers = null,
    List<UpdateExpenseItemRequestDto>? Items = null);
