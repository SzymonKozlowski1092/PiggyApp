using MediatR;
using PiggyApp.Identity.Application.Common.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.Logout
{
    public class LogoutCommand : IRequest<CommandResult>
    {
        public Guid DeviceId { get; set; }
    }
}
