namespace PiggyApp.Expenses.Application.ExpenseItems.Dtos.Requests
{
    public sealed record UpdateExpenseItemRequest(
        string Name,
        decimal UnitCostOriginalCurrency,
        decimal Quantity,
        int SplitTypeId,
        List<Guid> AllocationThreadMemberIds,
        int Position = 0);
}
