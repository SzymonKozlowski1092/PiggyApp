using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Threads;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Threads.Responses;

namespace PiggyApp.Frontend.Application.Threads.Queries.GetInviteCode;

internal sealed class GetInviteCodeQueryHandler(IThreadsApiClient client)
    : IRequestHandler<GetInviteCodeQuery, Result<InviteCodeResponseDto>>
{
    public async Task<Result<InviteCodeResponseDto>> Handle(GetInviteCodeQuery request, CancellationToken ct)
    {
        var result = await client.GetInviteCodeAsync(request.ThreadId, ct);
        return result.IsSuccess
            ? Result<InviteCodeResponseDto>.Success(result.Data!)
            : Result<InviteCodeResponseDto>.Failure(result.ToAppError("Nie udało się pobrać zaproszenia."));
    }
}
