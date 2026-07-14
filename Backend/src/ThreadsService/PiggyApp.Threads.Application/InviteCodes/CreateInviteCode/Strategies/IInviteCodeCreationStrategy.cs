using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.InviteCodes.CreateInviteCode.Strategies
{
    internal interface IInviteCodeCreationStrategy
    {
        ThreadTypeFilter SupportedThreadType { get; }

        Task<ApplicationResult<InviteCodeResponseDto>> CreateAsync(
            CreateInviteCodeCommand request,
            Guid creatorId,
            ThreadType threadType,
            DateTimeOffset now,
            CancellationToken cancellationToken);
    }
}
