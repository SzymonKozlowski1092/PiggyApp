namespace PiggyApp.Frontend.Contracts.Expenses.Responses;

public sealed record ExpenseItemResponseDto(
    Guid Id, Guid ExpenseId, int Position, string Name,
    decimal UnitCostOriginalCurrency, decimal Quantity,
    decimal LineTotalOriginalCurrency, decimal LineTotalThreadCurrency,
    SplitMethodResponseDto SplitMethod, List<ExpenseItemAllocationResponseDto> Allocations);

public sealed record SplitMethodResponseDto(int Id, string Name);

public sealed record ExpenseItemAllocationResponseDto(
    Guid ExpenseItemId, Guid ThreadMemberId,
    decimal AmountOwedOriginalCurrency, decimal AmountOwedThreadCurrency);

