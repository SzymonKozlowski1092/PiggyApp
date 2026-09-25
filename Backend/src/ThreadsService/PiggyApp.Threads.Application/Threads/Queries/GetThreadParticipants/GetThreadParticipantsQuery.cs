using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.Threads.Dtos;

namespace PiggyApp.Threads.Application.Threads.Queries.GetThreadParticipants;

public sealed record GetThreadParticipantsQuery(Guid ThreadId)
    : IRequest<ApplicationResult<ThreadParticipantsResponseDto>>;
