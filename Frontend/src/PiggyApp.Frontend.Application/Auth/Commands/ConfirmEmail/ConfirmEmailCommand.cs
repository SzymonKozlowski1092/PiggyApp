using MediatR;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.ConfirmEmail
{
    public sealed record ConfirmEmailCommand(
        string Email,
        string Code) : IRequest<Result<string>>;
}
