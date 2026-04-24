using MediatR;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.SendEmailVerificationCode
{
    public sealed record SendEmailVerificationCodeCommand(
        string Email) : IRequest<Result<string>>;
}
