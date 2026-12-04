using MediatR;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.ResetPassword
{
    public sealed record ResetPasswordCommand(
        string Email, string Code, string NewPassword, string RepeatNewPassword) : IRequest<ApplicationResult>;
}
