namespace PiggyApp.Frontend.Contracts.UserProfile.Account;

public sealed record CreateUserPreferencesRequestDto(Guid UserId, string CurrencyCode, string LanguageCode);
