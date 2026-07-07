using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Groups.Responses;
using PiggyApp.Frontend.Core.Constants.Common;
using PiggyApp.Frontend.Core.Constants.Threads.Groups;

namespace PiggyApp.Frontend.Application.Threads.Groups.Queries.GetLoggedInUserGroups
{
    public sealed record GetPagedLoggedUserGroupsQuery(
        string? SearchPhrase,
        int PageNumber,
        int PageSize,
        string? SortBy = GroupSortByConstants.UpdatedAt,
        SortDirection? SortDirection = SortDirection.Descending) : IRequest<Result<PagedResult<GroupPreviewResponseDto>>>;
}
