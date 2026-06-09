using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Profile.Queries
{
    public sealed record GetLoggedInUserProfileQuery : IRequest<Result<ProfileResponseDto>>;
}
