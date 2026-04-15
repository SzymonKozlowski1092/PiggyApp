using MediatR;
using PiggyApp.Application.Common.Result;

namespace PiggyApp.Application.Auth.Commands.Login
{
    public sealed record LoginCommand(
        string Email, 
        string Password) : IRequest<Result>;
}
