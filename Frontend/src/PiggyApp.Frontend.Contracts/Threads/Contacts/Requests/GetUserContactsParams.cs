using PiggyApp.Frontend.Contracts.Common.Requests;
using PiggyApp.Frontend.Core.Constants.Common;

namespace PiggyApp.Frontend.Contracts.Threads.Contacts.Requests
{
    public sealed record GetUserContactsParams : PaginationQuery
    {
        public string? SortBy { get; init; }

        public GetUserContactsParams(
            string? searchPhrase,
            int pageNumber,
            int pageSize,
            SortDirection? sortDirection = Core.Constants.Common.SortDirection.Descending,
            string? sortBy = null) :
            base(searchPhrase, pageNumber, pageSize, sortDirection)
        {
            SortBy = sortBy;
        }
    }
}
