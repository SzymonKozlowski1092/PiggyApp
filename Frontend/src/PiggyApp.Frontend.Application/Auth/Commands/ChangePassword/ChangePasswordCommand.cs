using MediatR;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.ChangePassword;

public sealed record ChangePasswordCommand(string OldPassword, string NewPassword, string RepeatNewPassword)
    : IRequest<Result>;
