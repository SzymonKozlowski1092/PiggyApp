namespace PiggyApp.Threads.Application.ExternalDtos.UserProfileService.Profile
{
    public sealed record ProfilePreviewResponse(
        Guid UserId,
        string Username);
}
