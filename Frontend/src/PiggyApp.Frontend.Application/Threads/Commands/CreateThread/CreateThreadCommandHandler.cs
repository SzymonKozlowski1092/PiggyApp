using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Threads;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Threads.Requests;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Core.Constants.Threads;

namespace PiggyApp.Frontend.Application.Threads.Commands.CreateThread;

internal sealed class CreateThreadCommandHandler(IThreadsApiClient client)
    : IRequestHandler<CreateThreadCommand, Result<ThreadDetailsResponseDto>>
{
    public async Task<Result<ThreadDetailsResponseDto>> Handle(CreateThreadCommand request, CancellationToken ct)
    {
        var result = request.ThreadType == ThreadTypeFilter.Contact
            ? await client.CreateContactAsync(new CreateContactRequest(request.Name, request.CurrencyCode), ct)
            : await client.CreateGroupAsync(new CreateGroupRequest(request.Name, request.CurrencyCode), ct);
        return result.IsSuccess
            ? Result<ThreadDetailsResponseDto>.Success(result.Data!)
            : Result<ThreadDetailsResponseDto>.Failure(result.ToAppError("Nie udało się utworzyć rachunku."));
    }
}
