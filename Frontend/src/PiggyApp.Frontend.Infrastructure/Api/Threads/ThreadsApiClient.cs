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
    }
}
