using MediatR;
using PiggyApp.Frontend.Application.Common.Result;

namespace PiggyApp.Frontend.Application.Auth.Commands.RefreshSession
{
    public sealed record RefreshSessionCommand(string RefreshToken) : IRequest<Result>;
}
