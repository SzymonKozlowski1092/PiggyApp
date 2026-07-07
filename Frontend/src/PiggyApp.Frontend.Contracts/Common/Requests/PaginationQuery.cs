using PiggyApp.Frontend.Core.Constants.Common;

namespace PiggyApp.Frontend.Contracts.Common.Requests
{
    public record PaginationQuery(
        string? SearchPhrase,
        int PageNumber,
        int PageSize,
        SortDirection? SortDirection = SortDirection.Descending);
}
