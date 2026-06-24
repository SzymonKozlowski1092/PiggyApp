using MediatR;
using PiggyApp.Backend.Shared.Application.Common;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Threads.Application.Threads.Contacts.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads.Contacts.Queries.GetPagedMyContacts
{
    public sealed record GetPagedMyContactsQuery(
        string? SearchPhrase,
        int PageNumber,
        int PageSize,
        string? SortBy,
        SortDirection SortDirection)
        : IRequest<ApplicationResult<PagedResult<ContactThreadResponseDto>>>;
}
