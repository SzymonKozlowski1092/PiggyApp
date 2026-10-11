using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Threads;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Threads.Requests;
using PiggyApp.Frontend.Contracts.Threads.Responses;

namespace PiggyApp.Frontend.Application.Threads.Commands.CreateInviteCode;

internal sealed class CreateInviteCodeCommandHandler(IThreadsApiClient client)
    : IRequestHandler<CreateInviteCodeCommand, Result<InviteCodeResponseDto>>
{
    public async Task<Result<InviteCodeResponseDto>> Handle(CreateInviteCodeCommand request, CancellationToken ct)
    {
        var result = await client.CreateInviteCodeAsync(new CreateInviteCodeRequest(request.ThreadType, request.ThreadId, request.CurrencyCode), ct);
        return result.IsSuccess
            ? Result<InviteCodeResponseDto>.Success(result.Data!)
            : Result<InviteCodeResponseDto>.Failure(result.ToAppError("Nie udało się utworzyć zaproszenia."));
    }
}
