namespace PiggyApp.Backend.Integrations.UserProfileService.Abstractions.Models.Profiles
{
    public sealed record ProfilePreviewResponse(
        Guid UserId,
        string Username);
}
