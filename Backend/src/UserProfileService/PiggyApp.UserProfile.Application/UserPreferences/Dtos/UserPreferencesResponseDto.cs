using PiggyApp.UserProfile.Application.Currencies.Dtos;
using PiggyApp.UserProfile.Application.Languages.Dtos;

namespace PiggyApp.UserProfile.Application.UserPreferences.Dtos
{
    public sealed record UserPreferencesResponseDto(
        Guid UserId,
        CurrencyPreviewResponseDto CurrencyPreview,
        LanguagePreviewResponseDto LanguagePreview);
}
