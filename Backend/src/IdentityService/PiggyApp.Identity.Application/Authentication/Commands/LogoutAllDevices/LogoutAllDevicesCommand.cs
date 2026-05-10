using MediatR;
using PiggyApp.Identity.Application.Common.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.LogoutAllDevices
{
    public class LogoutAllDevicesCommand : IRequest<CommandResult>
    { }
}
