using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Core.Constants.Threads;

namespace PiggyApp.Frontend.Application.Threads.Commands.CreateInviteCode;

public sealed record CreateInviteCodeCommand(ThreadTypeFilter ThreadType, Guid? ThreadId, string? CurrencyCode)
    : IRequest<Result<InviteCodeResponseDto>>;
