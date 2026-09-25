using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Account;

namespace PiggyApp.Frontend.Application.UserProfile.Account.Commands.CreateUserPreferences;

internal sealed class CreateUserPreferencesCommandHandler(IUserPreferencesApiClient apiClient, ISecureStorageService secureStorage)
    : IRequestHandler<CreateUserPreferencesCommand, Result<UserPreferencesResponseDto>>
{
    public async Task<Result<UserPreferencesResponseDto>> Handle(CreateUserPreferencesCommand request, CancellationToken ct)
    {
        var userId = await secureStorage.GetUserIdAsync();
        if (userId is null)
            return Result<UserPreferencesResponseDto>.Failure(new AppError(401, "Sesja wygasła. Zaloguj się ponownie."));
        if (string.IsNullOrWhiteSpace(request.CurrencyCode))
            return Result<UserPreferencesResponseDto>.Failure(new AppError(400, "Wybierz walutę konta."));

        // The only active language seeded by UserProfile is "pl" (LanguagesConfig).
        // There is no language catalog endpoint; use the application's supported Polish locale.
        var result = await apiClient.CreateAsync(new(userId.Value, request.CurrencyCode, "pl"), ct);

        // Another client or a previously timed-out request may already have created preferences.
        // The API has create-only semantics: recover its saved state, never attempt an overwrite.
        if (!result.IsSuccess && result.ErrorResponse?.Status == 409)
            result = await apiClient.GetByIdAsync(userId.Value, ct);

        return result.IsSuccess
            ? Result<UserPreferencesResponseDto>.Success(result.Data!)
            : Result<UserPreferencesResponseDto>.Failure(result.ToAppError("Nie udało się zapisać waluty konta."));
    }
}
