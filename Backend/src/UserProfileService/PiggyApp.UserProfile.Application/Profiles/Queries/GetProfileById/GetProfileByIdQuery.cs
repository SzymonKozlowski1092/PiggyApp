using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.UserProfile.Application.Profiles.Dtos.Responses;

namespace PiggyApp.UserProfile.Application.Profiles.Queries.GetProfileById
{
    public sealed record GetProfileByIdQuery(Guid UserId) : IRequest<ApplicationResult<ProfileResponseDto>>;
}
