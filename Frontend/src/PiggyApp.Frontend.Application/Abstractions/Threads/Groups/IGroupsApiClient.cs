using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Groups.Requests;
using PiggyApp.Frontend.Contracts.Threads.Groups.Responses;

namespace PiggyApp.Frontend.Application.Abstractions.Threads.Groups
{
    public interface IGroupsApiClient
    {
        Task<ApiResult<PagedResult<GroupPreviewResponseDto>>> GetPagedUserGroups(
            GetUserGroupsParams queryParams,
            CancellationToken ct = default);
    }
}
