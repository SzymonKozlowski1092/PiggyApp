using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.Threads.Groups;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Groups.Requests;
using PiggyApp.Frontend.Contracts.Threads.Groups.Responses;

namespace PiggyApp.Frontend.Application.Threads.Groups.Queries.GetLoggedInUserGroups
{
    internal class GetPagedLoggedUserGroupsQueryHandler(
        IGroupsApiClient groupsApiClient,
        ISecureStorageService secureStorageService)
        : IRequestHandler<GetPagedLoggedUserGroupsQuery, Result<PagedResult<GroupPreviewResponseDto>>>
    {
        public async Task<Result<PagedResult<GroupPreviewResponseDto>>> Handle(GetPagedLoggedUserGroupsQuery request, CancellationToken ct)
        {
            var userId = await secureStorageService.GetUserIdAsync();
            if (!userId.HasValue)
            {
                return Result<PagedResult<GroupPreviewResponseDto>>.Failure(
                    new AppError(401, "Sesja wygasła. Zaloguj się ponownie."));
            }

            var apiResult = await groupsApiClient.GetPagedUserGroups(
                new GetUserGroupsParams(
                    searchPhrase: request.SearchPhrase,
                    pageNumber: request.PageNumber,
                    pageSize: request.PageSize,
                    sortBy: request.SortBy,
                    sortDirection: request.SortDirection),
                ct);

            if (!apiResult.IsSuccess)
            {
                return Result<PagedResult<GroupPreviewResponseDto>>.Failure(
                    apiResult.ToAppError("Nie udało się pobrać danych grup. Spróbuj ponownie za chwilę."));
            }

            return Result<PagedResult<GroupPreviewResponseDto>>.Success(apiResult.Data!);
        }
    }
}
