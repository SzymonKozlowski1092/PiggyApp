namespace PiggyApp.Frontend.Contracts.UserProfile.Profile.Responses
{
    public sealed record ProfileResponseDto(
        Guid UserId,
        string Username,
        string? AvatarUrl);
}
