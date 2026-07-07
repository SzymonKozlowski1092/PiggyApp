namespace PiggyApp.Frontend.Contracts.Common.Responses
{
    public sealed record PagedResult<T>(
        IEnumerable<T> Items,
        int TotalPages,
        int TotalItemsCount,
        int ItemsFrom,
        int ItemsTo);
}
