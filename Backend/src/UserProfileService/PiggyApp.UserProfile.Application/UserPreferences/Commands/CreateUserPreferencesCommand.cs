using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.UserProfile.Application.UserPreferences.Dtos;

namespace PiggyApp.UserProfile.Application.UserPreferences.Commands
{
    public sealed record CreateUserPreferencesCommand(
        Guid UserId,
        string CurrencyCode,
        string LanguageCode) : IRequest<ApplicationResult<UserPreferencesResponseDto>>;
}
