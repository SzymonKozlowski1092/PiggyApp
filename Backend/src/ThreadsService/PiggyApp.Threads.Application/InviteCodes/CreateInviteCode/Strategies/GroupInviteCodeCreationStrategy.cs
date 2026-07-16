using AutoMapper;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.InviteCodes.CreateInviteCode.Strategies
{
    internal sealed class GroupInviteCodeCreationStrategy(
        IInviteCodeRepository inviteCodeRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IThreadRepository threadRepository,
        IThreadAuthorizationService threadAuthorizationService)
        : InviteCodeCreationStrategy(inviteCodeRepository, unitOfWork, mapper)
    {
        public override ThreadTypeFilter SupportedThreadType => ThreadTypeFilter.Group;

        public override async Task<ApplicationResult<InviteCodeResponseDto>> CreateAsync(
            CreateInviteCodeCommand request,
            Guid creatorId,
            ThreadType threadType,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            if (!request.ThreadId.HasValue)
            {
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new UnprocessableEntity("Thread ID is required for a group invite code."));
            }

            var threadId = request.ThreadId.Value;
            var thread = await threadRepository.GetByIdAsync(threadId, cancellationToken);
            if (thread is null)
            {
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new NotFound($"Group thread with ID {threadId} was not found."));
            }

            if (thread is not GroupThread)
            {
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new UnprocessableEntity("Invite codes for existing threads can only target groups."));
            }

            var authorizationResult = await threadAuthorizationService.RequireAnyRoleAsync(
                threadId,
                creatorId,
                [ThreadMemberRoleConstants.OwnerId, ThreadMemberRoleConstants.AdminId],
                cancellationToken);
            if (authorizationResult.IsFailure)
            {
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    authorizationResult.Error!);
            }

            var activeInviteCode = await InviteCodeRepository.GetActiveByThreadIdAsync(
                threadId,
                cancellationToken,
                now);
            if (activeInviteCode is not null)
            {
                return ApplicationResult<InviteCodeResponseDto>.Success(
                    Mapper.Map<InviteCodeResponseDto>(activeInviteCode));
            }

            var createInviteCodeResult = InviteCode.CreateForGroup(
                threadId,
                creatorId,
                threadType.InviteCodeMaxUses,
                now.AddMinutes(threadType.InviteCodeLifetimeMinutes),
                now);

            return await PersistAsync(createInviteCodeResult, cancellationToken);
        }
    }
}
