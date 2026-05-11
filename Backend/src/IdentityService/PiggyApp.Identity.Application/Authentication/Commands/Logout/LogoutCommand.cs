using MediatR;
using PiggyApp.Backend.Shared.Results.Application;

namespace PiggyApp.Identity.Application.Authentication.Commands.Logout
{
    public class LogoutCommand : IRequest<ApplicationResult>
    {
        public Guid DeviceId { get; set; }
    }
}
