namespace PiggyApp.Frontend.Contracts.Expenses.Requests;

public sealed record ExpensePatchRequestDto(
    string? Name, List<UpdateExpensePayerRequestDto>? Payers,
    List<UpdateExpenseItemRequestDto>? Items);

public sealed record UpdateExpensePayerRequestDto(
    Guid ThreadMemberId, decimal AmountPaidOriginalCurrency);

public sealed record UpdateExpenseItemRequestDto(
    string Name, decimal UnitCostOriginalCurrency, decimal Quantity,
    int SplitTypeId, List<Guid> AllocationThreadMemberIds, int Position = 0);

