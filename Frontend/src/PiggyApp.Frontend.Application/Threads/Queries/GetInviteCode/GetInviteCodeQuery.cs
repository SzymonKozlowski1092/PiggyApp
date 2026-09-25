using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Threads.Responses;

namespace PiggyApp.Frontend.Application.Threads.Queries.GetInviteCode;

public sealed record GetInviteCodeQuery(Guid? ThreadId) : IRequest<Result<InviteCodeResponseDto>>;
