namespace PiggyApp.Expenses.Application.Integrations.Models.UserProfile
{
    public sealed record ProfilePreviewResponseDto(
        Guid UserId,
        string Username);
}
