using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Core.Constants.Threads;

namespace PiggyApp.Frontend.Application.Threads.Commands.CreateThread;

public sealed record CreateThreadCommand(string Name, string CurrencyCode, ThreadTypeFilter ThreadType)
    : IRequest<Result<ThreadDetailsResponseDto>>;
