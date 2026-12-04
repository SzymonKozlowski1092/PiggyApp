using MediatR;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.ChangeEmail;

public sealed record SendChangeEmailCommand(string NewEmail) : IRequest<Result>;
