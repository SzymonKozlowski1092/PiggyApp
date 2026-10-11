using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Threads.Responses;

namespace PiggyApp.Frontend.Application.Threads.Queries.GetThreadDetails;

public sealed record GetThreadDetailsQuery(Guid ThreadId) : IRequest<Result<ThreadDetailsResponseDto>>;
