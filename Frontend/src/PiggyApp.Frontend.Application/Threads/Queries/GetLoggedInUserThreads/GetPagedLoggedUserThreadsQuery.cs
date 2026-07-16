using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Core.Constants.Threads;

namespace PiggyApp.Frontend.Application.Threads.Queries.GetLoggedInUserThreads
{
    public sealed record GetPagedLoggedUserThreadsQuery(
        string? SearchPhrase,
        int PageNumber,
        int PageSize,
        ThreadTypeFilter ThreadType)
        : IRequest<Result<PagedResult<ThreadPreviewResponseDto>>>;
}
