using MediatR;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.SendPasswordReset;

public sealed record SendPasswordResetCommand(string Email) : IRequest<Result>;
