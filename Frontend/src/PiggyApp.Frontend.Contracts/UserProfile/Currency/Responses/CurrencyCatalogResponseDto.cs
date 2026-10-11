namespace PiggyApp.Frontend.Contracts.UserProfile.Currency.Responses;

public sealed record CurrencyCatalogResponseDto(int Id, string Code, string Name, string? Symbol, int Precision);

