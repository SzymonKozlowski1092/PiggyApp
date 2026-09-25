using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Threads;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;

namespace PiggyApp.Frontend.Application.Threads.Commands.UseInviteCode;

internal sealed class UseInviteCodeCommandHandler(IThreadsApiClient client) : IRequestHandler<UseInviteCodeCommand, Result>
{
    public async Task<Result> Handle(UseInviteCodeCommand request, CancellationToken ct)
    {
        var result = await client.UseInviteCodeAsync(request.Code, ct);
        return result.IsSuccess ? Result.Success() : Result.Failure(result.ToAppError("Nie udało się użyć zaproszenia."));
    }
}
