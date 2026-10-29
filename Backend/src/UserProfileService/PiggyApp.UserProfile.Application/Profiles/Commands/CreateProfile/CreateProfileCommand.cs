using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.UserProfile.Application.Profiles.Dtos.Responses;

namespace PiggyApp.UserProfile.Application.Profiles.Commands.CreateProfile
{
    public sealed record CreateProfileCommand(
        Guid UserId,
        string Username,
        string? AvatarUrl) : IRequest<ApplicationResult<ProfileResponseDto>>;
}
