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
    }
}
