using PiggyApp.Shared.Utils.Domain.Constants;

namespace PiggyApp.Expenses.Api.Models.Expenses
{
    public sealed record GetThreadExpensesRequestQuery(
        Guid? Cursor = null,
        int Count = 20,
        SortDirection SortDirection = SortDirection.Descending);
}
