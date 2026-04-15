using MediatR;
using PiggyApp.Application.Common.Result;

namespace PiggyApp.Application.Auth.Commands.RefreshSession
{
    public sealed record RefreshSessionCommand(string RefreshToken) : IRequest<Result>;
}
