using MediatR;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.Register
{
    public sealed record RegisterCommand(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        DateOnly DateOfBirth,
        string Username,
        int CurrencyId,
        int LanguageId) : IRequest<Result<string>>;
}
