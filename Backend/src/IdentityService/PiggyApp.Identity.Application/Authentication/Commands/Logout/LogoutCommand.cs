using MediatR;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.Logout
{
    public class LogoutCommand : IRequest<ApplicationResult>
    {
        public Guid DeviceId { get; set; }
    }
}
