using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Contacts.Responses;
using PiggyApp.Frontend.Core.Constants.Common;
using PiggyApp.Frontend.Core.Constants.Threads.Contacts;

namespace PiggyApp.Frontend.Application.Threads.Contacts.Queries.GetLoggedInUserContacts
{
    public sealed record GetPagedLoggedUserContactsQuery(
        string? SearchPhrase,
        int PageNumber,
        int PageSize,
        string? SortBy = ContactSortByConstants.UpdatedAt,
        SortDirection? SortDirection = SortDirection.Descending) : IRequest<Result<PagedResult<ContactThreadResponseDto>>>;
}
