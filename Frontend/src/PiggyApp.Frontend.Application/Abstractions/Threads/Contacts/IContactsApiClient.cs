using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Contacts.Requests;
using PiggyApp.Frontend.Contracts.Threads.Contacts.Responses;

namespace PiggyApp.Frontend.Application.Abstractions.Threads.Contacts
{
    public interface IContactsApiClient
    {
        Task<ApiResult<PagedResult<ContactThreadResponseDto>>> GetPagedUserContacts(
            GetUserContactsParams queryParams,
            CancellationToken ct = default);
    }
}
