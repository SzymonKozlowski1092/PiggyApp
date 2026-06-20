using MediatR;
using PiggyApp.Backend.Shared.Application.Common;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads.Groups.Queries.GetPagedMyGroups
{
    public sealed record GetPagedMyGroupsQuery(
        string? SearchPhrase,
        int PageNumber,
        int PageSize,
        string? SortBy,
        SortDirection SortDirection) : IRequest<ApplicationResult<PagedResult<GroupThreadPreviewResponseDto>>>;
}
