using PiggyApp.Frontend.Application.Abstractions.Threads.Contacts;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Contacts.Requests;
using PiggyApp.Frontend.Contracts.Threads.Contacts.Responses;
using PiggyApp.Frontend.Infrastructure.Api.Common;

namespace PiggyApp.Frontend.Infrastructure.Api.Threads.Contacts
{
    internal sealed class ContactsApiClient : BaseApiClient, IContactsApiClient
    {
        public ContactsApiClient(HttpClient httpClient) : base(httpClient) { }

        public Task<ApiResult<PagedResult<ContactThreadResponseDto>>> GetPagedUserContacts(
            GetUserContactsParams queryParams,
            CancellationToken ct = default)
            => SendAsync<PagedResult<ContactThreadResponseDto>>(
                HttpMethod.Get,
                "threads/contacts",
                queryParams,
                ct);
    }
}
