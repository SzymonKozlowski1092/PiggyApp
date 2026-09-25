using MediatR;
using PiggyApp.Backend.Shared.Application.Common;
using PiggyApp.Backend.Shared.Application.Results;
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
