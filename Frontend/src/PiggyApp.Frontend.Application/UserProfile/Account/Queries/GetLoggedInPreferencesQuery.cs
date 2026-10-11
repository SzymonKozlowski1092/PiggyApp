using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Account;

namespace PiggyApp.Frontend.Application.UserProfile.Account.Queries;

public sealed record GetLoggedInPreferencesQuery : IRequest<Result<UserPreferencesResponseDto>>;

internal sealed class GetLoggedInPreferencesQueryHandler(IUserPreferencesApiClient apiClient, ISecureStorageService secureStorage)
    : IRequestHandler<GetLoggedInPreferencesQuery, Result<UserPreferencesResponseDto>>
{
    public async Task<Result<UserPreferencesResponseDto>> Handle(GetLoggedInPreferencesQuery request, CancellationToken ct)
    {
        var userId = await secureStorage.GetUserIdAsync();
        if (userId is null)
            return Result<UserPreferencesResponseDto>.Failure(new AppError(401, "Sesja wygasła. Zaloguj się ponownie."));
        var result = await apiClient.GetByIdAsync(userId.Value, ct);
        return result.IsSuccess
            ? Result<UserPreferencesResponseDto>.Success(result.Data!)
            : Result<UserPreferencesResponseDto>.Failure(result.ToAppError("Nie udało się pobrać preferencji."));
    }
}
