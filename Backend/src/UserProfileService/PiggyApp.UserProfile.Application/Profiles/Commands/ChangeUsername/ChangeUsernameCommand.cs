using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.UserProfile.Application.Profiles.Dtos.Responses;

namespace PiggyApp.UserProfile.Application.Profiles.Commands.ChangeUsername
{
    public sealed record ChangeUsernameCommand(string Username) : IRequest<ApplicationResult<ProfileResponseDto>>;
}
