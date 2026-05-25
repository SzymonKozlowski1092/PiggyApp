using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.UserProfile.Application.UserPreferences.Dtos;

namespace PiggyApp.UserProfile.Application.UserPreferences.Queries.GetUserPreferencesById
{
    public sealed record GetUserPreferencesByIdQuery(Guid UserId) : IRequest<ApplicationResult<UserPreferencesResponseDto>>;
}
