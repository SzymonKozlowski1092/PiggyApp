using MediatR;
using PiggyApp.Application.Common.Results;

namespace PiggyApp.Application.Authentication.Commands.LogoutAllDevices
{
    public class LogoutAllDevicesCommand : IRequest<CommandResult>
    { }
}
