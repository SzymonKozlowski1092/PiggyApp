using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Account;

namespace PiggyApp.Frontend.Application.UserProfile.Account.Queries;

public sealed record GetLoggedInAccountQuery : IRequest<Result<AccountResponseDto>>;

internal sealed class GetLoggedInAccountQueryHandler(IAccountApiClient apiClient, ISecureStorageService secureStorage)
    : IRequestHandler<GetLoggedInAccountQuery, Result<AccountResponseDto>>
{
    public async Task<Result<AccountResponseDto>> Handle(GetLoggedInAccountQuery request, CancellationToken ct)
    {
        var userId = await secureStorage.GetUserIdAsync();
        if (userId is null)
            return Result<AccountResponseDto>.Failure(new AppError(401, "Sesja wygasła. Zaloguj się ponownie."));
        var result = await apiClient.GetByIdAsync(userId.Value, ct);
        return result.IsSuccess
            ? Result<AccountResponseDto>.Success(result.Data!)
            : Result<AccountResponseDto>.Failure(result.ToAppError("Nie udało się pobrać danych konta."));
    }
}
