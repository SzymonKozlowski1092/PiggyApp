using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Requests;
using PiggyApp.Frontend.Contracts.Threads.Responses;

namespace PiggyApp.Frontend.Application.Abstractions.Threads
{
    public interface IThreadsApiClient
    {
        Task<ApiResult<PagedResult<ThreadPreviewResponseDto>>> GetPagedUserThreads(
            GetUserThreadsParams queryParams,
            CancellationToken ct = default);

        Task<ApiResult<ThreadDetailsResponseDto>> GetByIdAsync(Guid threadId, CancellationToken ct = default);
        Task<ApiResult<ThreadDetailsResponseDto>> CreateGroupAsync(CreateGroupRequest request, CancellationToken ct = default);
        Task<ApiResult<ThreadDetailsResponseDto>> CreateContactAsync(CreateContactRequest request, CancellationToken ct = default);
        Task<ApiResult<InviteCodeResponseDto>> GetInviteCodeAsync(Guid? threadId, CancellationToken ct = default);
        Task<ApiResult<InviteCodeResponseDto>> CreateInviteCodeAsync(CreateInviteCodeRequest request, CancellationToken ct = default);
        Task<ApiResult> UseInviteCodeAsync(string inviteCode, CancellationToken ct = default);
    }
}
