namespace PiggyApp.UserProfile.Application.Currencies.Dtos
{
    public sealed record CurrencyCatalogResponseDto(
        int Id,
        string Code,
        string Name,
        string? Symbol,
        int Precision);
}
