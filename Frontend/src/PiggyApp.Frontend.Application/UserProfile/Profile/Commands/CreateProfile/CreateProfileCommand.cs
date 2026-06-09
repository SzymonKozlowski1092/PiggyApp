using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Profile.Commands.CreateProfile
{
    public sealed record CreateProfileCommand(
        string Username,
        string? AvatarUrl) : IRequest<Result<ProfileResponseDto>>;
}
