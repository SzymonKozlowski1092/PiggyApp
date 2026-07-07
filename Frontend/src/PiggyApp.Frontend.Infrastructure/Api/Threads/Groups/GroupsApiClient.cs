using PiggyApp.Frontend.Application.Abstractions.Threads.Groups;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Groups.Requests;
using PiggyApp.Frontend.Contracts.Threads.Groups.Responses;
using PiggyApp.Frontend.Infrastructure.Api.Common;

namespace PiggyApp.Frontend.Infrastructure.Api.Threads.Groups
{
    internal sealed class GroupsApiClient : BaseApiClient, IGroupsApiClient
    {
        public GroupsApiClient(HttpClient httpClient) : base(httpClient) { }

        public Task<ApiResult<PagedResult<GroupPreviewResponseDto>>> GetPagedUserGroups(
            GetUserGroupsParams queryParams,
            CancellationToken ct = default)
            => SendAsync<PagedResult<GroupPreviewResponseDto>>(
                HttpMethod.Get,
                "threads/groups",
                queryParams,
                ct);
    }
}
