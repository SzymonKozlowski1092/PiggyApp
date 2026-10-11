namespace PiggyApp.Frontend.Contracts.UserProfile.Account;

public sealed record AccountResponseDto(Guid Id, string Email, int Status);
public sealed record CurrencyPreferenceDto(int Id, string Code, int Precision);
public sealed record LanguagePreferenceDto(int Id, string Code);
public sealed record UserPreferencesResponseDto(
    Guid UserId,
    CurrencyPreferenceDto CurrencyPreview,
    LanguagePreferenceDto LanguagePreview);
