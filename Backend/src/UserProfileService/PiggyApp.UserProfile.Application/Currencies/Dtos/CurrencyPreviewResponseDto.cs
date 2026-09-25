namespace PiggyApp.UserProfile.Application.Currencies.Dtos
{
    public sealed record CurrencyPreviewResponseDto(
        int Id,
        string Code,
        int Precision);
}
