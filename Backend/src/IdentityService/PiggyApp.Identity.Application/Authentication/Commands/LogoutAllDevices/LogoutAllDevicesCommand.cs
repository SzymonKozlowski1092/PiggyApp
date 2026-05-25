using MediatR;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.LogoutAllDevices
{
    public class LogoutAllDevicesCommand : IRequest<ApplicationResult>
    { }
}
