using MediatR;
using PiggyApp.Backend.Shared.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.LogoutAllDevices
{
    public class LogoutAllDevicesCommand : IRequest<ApplicationResult>
    { }
}
