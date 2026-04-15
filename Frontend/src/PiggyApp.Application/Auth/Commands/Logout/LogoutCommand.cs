using MediatR;
using PiggyApp.Application.Common.Result;

namespace PiggyApp.Application.Auth.Commands.Logout
{
    public sealed record LogoutCommand : IRequest<Result>;
}
