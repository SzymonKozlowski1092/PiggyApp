using MediatR;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.LogoutAllDevices
{
    public class LogoutAllDevicesCommand : IRequest<ApplicationResult>
    { }
}
