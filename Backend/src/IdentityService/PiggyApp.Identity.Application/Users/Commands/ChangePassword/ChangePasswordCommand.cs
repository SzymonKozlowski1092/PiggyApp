using MediatR;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Identity.Application.Users.Commands.ChangePassword
{
    public sealed record ChangePasswordCommand(
        string oldPassword,
        string newPassword,
        string repeatNewPassword) : IRequest<ApplicationResult>;
}
