namespace PiggyApp.Frontend.Contracts.Auth.Requests
{
    public sealed record RegisterRequest(
        string? Email,
        string? Password,
        string? FirstName,
        string? LastName,
        DateOnly? DateOfBirth,
        string? Username,
        int? CurrencyId,
        int? LanguageId,
        string? AvatarUrl = null);
}