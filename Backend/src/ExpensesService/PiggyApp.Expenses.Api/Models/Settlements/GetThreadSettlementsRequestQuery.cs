using PiggyApp.Backend.Shared.Domain.Constants;

namespace PiggyApp.Expenses.Api.Models.Settlements
{
    public sealed record GetThreadSettlementsRequestQuery(
        Guid? Cursor = null,
        int Count = 20,
        SortDirection SortDirection = SortDirection.Descending,
        Guid? ThreadMemberId = null);
}
