namespace PiggyApp.Shared.Abstractions.Communication.UserProfileService.Models.Profiles
{
    public sealed record ProfilePreviewResponse(
        Guid UserId,
        string Username);
}
