namespace PiggyApp.Frontend.Contracts.UserProfile.Profile.Requests
{
    public sealed record CreateProfileRequestDto(
        Guid UserId,
        string Username,
        string? AvatarUrl);
}
