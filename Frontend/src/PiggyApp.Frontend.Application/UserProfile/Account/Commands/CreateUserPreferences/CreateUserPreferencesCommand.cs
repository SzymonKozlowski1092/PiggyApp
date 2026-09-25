using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.UserProfile.Account;

namespace PiggyApp.Frontend.Application.UserProfile.Account.Commands.CreateUserPreferences;

public sealed record CreateUserPreferencesCommand(string CurrencyCode) : IRequest<Result<UserPreferencesResponseDto>>;
