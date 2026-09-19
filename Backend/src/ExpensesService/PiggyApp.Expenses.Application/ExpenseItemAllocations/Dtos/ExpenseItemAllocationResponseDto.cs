namespace PiggyApp.Expenses.Application.ExpenseItemAllocations.Dtos
{
    public sealed record ExpenseItemAllocationResponseDto(
        Guid ExpenseItemId,
        Guid ThreadMemberId,
        decimal AmountOwedOriginalCurrency,
        decimal AmountOwedThreadCurrency);
}
