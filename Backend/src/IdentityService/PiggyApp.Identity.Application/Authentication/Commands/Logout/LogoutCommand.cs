using MediatR;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.Logout
{
    public class LogoutCommand : IRequest<ApplicationResult>
    {
        public Guid DeviceId { get; set; }
    }
}
