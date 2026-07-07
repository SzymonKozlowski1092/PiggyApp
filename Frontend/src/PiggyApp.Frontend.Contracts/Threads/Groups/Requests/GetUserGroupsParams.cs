using PiggyApp.Frontend.Contracts.Common.Requests;
using PiggyApp.Frontend.Core.Constants.Common;

namespace PiggyApp.Frontend.Contracts.Threads.Groups.Requests
{
    public sealed record GetUserGroupsParams : PaginationQuery
    {
        public string? SortBy { get; init; }

        public GetUserGroupsParams(
            string? searchPhrase, 
            int pageNumber, 
            int pageSize, 
            SortDirection? sortDirection = Core.Constants.Common.SortDirection.Ascending,
            string? sortBy = null) : 
            base(searchPhrase, pageNumber, pageSize, sortDirection) 
        {
            SortBy = sortBy;
        }
    }
}
