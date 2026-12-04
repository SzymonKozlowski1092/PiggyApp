using MediatR;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Identity.Application.Authentication.Commands.SendPasswordReset;

public sealed record SendPasswordResetCommand(string Email) : IRequest<ApplicationResult>;
