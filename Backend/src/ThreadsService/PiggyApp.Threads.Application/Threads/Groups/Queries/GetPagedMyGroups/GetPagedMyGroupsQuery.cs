using MediatR;
using PiggyApp.Backend.Shared.Application.Common;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.Threads.Groups.Queries.GetPagedMyGroups
{
    public sealed record GetPagedMyGroupsQuery(
        string? SearchPhrase,
        int PageNumber,
        int PageSize,
        string? SortBy = nameof(GroupThread.UpdatedAt),
        SortDirection? SortDirection = SortDirection.Descending) 
        : IRequest<ApplicationResult<PagedResult<GroupThreadPreviewResponseDto>>>;
}
