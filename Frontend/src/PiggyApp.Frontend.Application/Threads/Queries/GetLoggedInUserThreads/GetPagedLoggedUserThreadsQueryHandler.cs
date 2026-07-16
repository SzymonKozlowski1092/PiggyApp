using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.Threads;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Common.Responses;
using PiggyApp.Frontend.Contracts.Threads.Requests;
using PiggyApp.Frontend.Contracts.Threads.Responses;

namespace PiggyApp.Frontend.Application.Threads.Queries.GetLoggedInUserThreads
{
    internal sealed class GetPagedLoggedUserThreadsQueryHandler(
        IThreadsApiClient threadsApiClient,
        ISecureStorageService secureStorageService)
        : IRequestHandler<GetPagedLoggedUserThreadsQuery, Result<PagedResult<ThreadPreviewResponseDto>>>
    {
        public async Task<Result<PagedResult<ThreadPreviewResponseDto>>> Handle(
            GetPagedLoggedUserThreadsQuery request,
            CancellationToken ct)
        {
            var userId = await secureStorageService.GetUserIdAsync();
            if (!userId.HasValue)
            {
                return Result<PagedResult<ThreadPreviewResponseDto>>.Failure(
                    new AppError(401, "Sesja wygasła. Zaloguj się ponownie."));
            }

            var apiResult = await threadsApiClient.GetPagedUserThreads(
                new GetUserThreadsParams(
                    request.SearchPhrase,
                    request.PageNumber,
                    request.PageSize,
                    request.ThreadType),
                ct);

            if (!apiResult.IsSuccess)
            {
                return Result<PagedResult<ThreadPreviewResponseDto>>.Failure(
                    apiResult.ToAppError("Nie udało się pobrać listy. Spróbuj ponownie za chwilę."));
            }

            return Result<PagedResult<ThreadPreviewResponseDto>>.Success(apiResult.Data!);
        }
    }
}
