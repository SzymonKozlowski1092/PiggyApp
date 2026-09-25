using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Threads;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Threads.Responses;

namespace PiggyApp.Frontend.Application.Threads.Queries.GetThreadDetails;

internal sealed class GetThreadDetailsQueryHandler(IThreadsApiClient client)
    : IRequestHandler<GetThreadDetailsQuery, Result<ThreadDetailsResponseDto>>
{
    public async Task<Result<ThreadDetailsResponseDto>> Handle(GetThreadDetailsQuery request, CancellationToken ct)
    {
        var result = await client.GetByIdAsync(request.ThreadId, ct);
        return result.IsSuccess
            ? Result<ThreadDetailsResponseDto>.Success(result.Data!)
            : Result<ThreadDetailsResponseDto>.Failure(result.ToAppError("Nie udało się pobrać rachunku."));
    }
}
