using MediatR;
using PiggyApp.Application.Common.Results;

namespace PiggyApp.Application.Authentication.Commands.Logout
{
    public class LogoutCommand : IRequest<CommandResult>
    {
        public Guid DeviceId { get; set; }
    }
}
