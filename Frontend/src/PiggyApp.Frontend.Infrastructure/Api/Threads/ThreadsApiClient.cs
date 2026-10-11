using PiggyApp.Frontend.Application.Abstractions.Threads;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Requests;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Infrastructure.Api.Common;

namespace PiggyApp.Frontend.Infrastructure.Api.Threads
{
    internal sealed class ThreadsApiClient(HttpClient httpClient)
        : BaseApiClient(httpClient), IThreadsApiClient
    {
        public Task<ApiResult<PagedResult<ThreadPreviewResponseDto>>> GetPagedUserThreads(
            GetUserThreadsParams queryParams,
            CancellationToken ct = default)
            => SendAsync<PagedResult<ThreadPreviewResponseDto>>(
                HttpMethod.Get,
                "threads",
                queryParams,
                ct);

        public Task<ApiResult<ThreadDetailsResponseDto>> GetByIdAsync(Guid threadId, CancellationToken ct = default)
            => SendAsync<ThreadDetailsResponseDto>(HttpMethod.Get, $"threads/{threadId}", queryParams: null, ct: ct);

        public Task<ApiResult<ThreadDetailsResponseDto>> CreateGroupAsync(CreateGroupRequest request, CancellationToken ct = default)
            => SendAsync<ThreadDetailsResponseDto, CreateGroupRequest>(HttpMethod.Post, "threads/groups", request, ct);

        public Task<ApiResult<ThreadDetailsResponseDto>> CreateContactAsync(CreateContactRequest request, CancellationToken ct = default)
            => SendAsync<ThreadDetailsResponseDto, CreateContactRequest>(HttpMethod.Post, "threads/contacts", request, ct);

        public Task<ApiResult<InviteCodeResponseDto>> GetInviteCodeAsync(Guid? threadId, CancellationToken ct = default)
            => SendAsync<InviteCodeResponseDto>(HttpMethod.Get,
                threadId.HasValue ? $"threads/{threadId}/invite-codes" : "threads/contacts/invite-codes", queryParams: null, ct: ct);

        public Task<ApiResult<InviteCodeResponseDto>> CreateInviteCodeAsync(CreateInviteCodeRequest request, CancellationToken ct = default)
            => SendAsync<InviteCodeResponseDto, CreateInviteCodeRequest>(HttpMethod.Post, "threads/invite-codes", request, ct);

        public Task<ApiResult> UseInviteCodeAsync(string inviteCode, CancellationToken ct = default)
            => SendAsync(HttpMethod.Post, $"threads/invite-codes/{Uri.EscapeDataString(inviteCode)}/use", ct);
    }
}
