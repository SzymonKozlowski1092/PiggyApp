using MediatR;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Threads.Commands.UseInviteCode;

public sealed record UseInviteCodeCommand(string Code) : IRequest<Result>;
