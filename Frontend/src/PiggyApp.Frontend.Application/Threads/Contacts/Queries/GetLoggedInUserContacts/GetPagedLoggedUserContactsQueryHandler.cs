using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.Threads.Contacts;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Contacts.Requests;
using PiggyApp.Frontend.Contracts.Threads.Contacts.Responses;

namespace PiggyApp.Frontend.Application.Threads.Contacts.Queries.GetLoggedInUserContacts
{
    internal class GetPagedLoggedUserContactsQueryHandler(
        IContactsApiClient contactsApiClient,
        ISecureStorageService secureStorageService)
        : IRequestHandler<GetPagedLoggedUserContactsQuery, Result<PagedResult<ContactThreadResponseDto>>>
    {
        public async Task<Result<PagedResult<ContactThreadResponseDto>>> Handle(GetPagedLoggedUserContactsQuery request, CancellationToken ct)
        {
            var userId = await secureStorageService.GetUserIdAsync();
            if (!userId.HasValue)
            {
                return Result<PagedResult<ContactThreadResponseDto>>.Failure(
                    new AppError(401, "Sesja wygasła. Zaloguj się ponownie."));
            }

            var apiResult = await contactsApiClient.GetPagedUserContacts(
                new GetUserContactsParams(
                    searchPhrase: request.SearchPhrase,
                    pageNumber: request.PageNumber,
                    pageSize: request.PageSize,
                    sortBy: request.SortBy,
                    sortDirection: request.SortDirection),
                ct);

            if (!apiResult.IsSuccess)
            {
                return Result<PagedResult<ContactThreadResponseDto>>.Failure(
                    apiResult.ToAppError("Nie udało się pobrać danych kontaktów. Spróbuj ponownie za chwilę."));
            }

            return Result<PagedResult<ContactThreadResponseDto>>.Success(apiResult.Data!);
        }
    }
}
