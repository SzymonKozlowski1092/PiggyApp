using MediatR;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.Logout
{
    public sealed record LogoutCommand(bool AllDevices = false) : IRequest<Result>;
}
