using MediatR;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.Login
{
    public sealed record LoginCommand(
        string Email, 
        string Password) : IRequest<Result>;
}
