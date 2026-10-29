using MediatR;
using PiggyApp.Shared.Utils.Application.Common;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Threads.Application.Threads.Dtos;
using PiggyApp.Threads.Domain.Constants;

namespace PiggyApp.Threads.Application.Threads.Queries.GetPagedUserThreads
{
    public sealed record GetPagedUserThreadsQuery(
        string? SearchPhrase,
        int PageNumber,
        int PageSize,
        ThreadTypeFilter? ThreadType = null)
        : IRequest<ApplicationResult<PagedResult<ThreadPreviewResponseDto>>>;
}
