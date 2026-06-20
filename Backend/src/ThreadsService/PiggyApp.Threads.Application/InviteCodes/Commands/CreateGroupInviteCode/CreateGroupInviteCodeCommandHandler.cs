using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.InviteCodes.Commands.CreateGroupInviteCode
{
    internal sealed class CreateGroupInviteCodeCommandHandler(
        IGroupThreadRepository groupThreadRepository,
        IInviteCodeRepository inviteCodeRepository,
        IThreadTypeRepository threadTypeRepository,
        IGroupThreadAuthorizationService groupThreadAuthorizationService,
        IUserContext userContext,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IDateTimeProvider dateTimeProvider,
        ILogger<CreateGroupInviteCodeCommandHandler> logger) : IRequestHandler<CreateGroupInviteCodeCommand, ApplicationResult<InviteCodeResponseDto>>
        
    {
        public async Task<ApplicationResult<InviteCodeResponseDto>> Handle(CreateGroupInviteCodeCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation($"Handling {nameof(CreateGroupInviteCodeCommand)}");

            var now = dateTimeProvider.UtcNow;

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue) 
            {
                logger.LogWarning(
                    "Unauthorized attempt to create invite code. IsAuthenticated: {IsAuthenticated}, UserId: {UserId}",
                    userContext.IsAuthenticated,
                    userContext.UserId);

                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(new Unauthorized("User must be authenticated to create an invite code."));
            }

            var thread = await groupThreadRepository.GetByIdAsync(request.GroupThreadId, cancellationToken);
            if(thread is null)
            {
                logger.LogInformation("Group thread was not found: {GroupThreadId}", request.GroupThreadId);
                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(new NotFound($"Group thread with ID {request.GroupThreadId} was not found."));
            }

            var authorizationResult = await groupThreadAuthorizationService.RequireAnyRoleAsync(
                request.GroupThreadId,
                userContext.UserId.Value,
                [GroupThreadMemberRoleConstants.OwnerId, GroupThreadMemberRoleConstants.AdminId],
                cancellationToken);
            if (authorizationResult.IsFailure)
            {
                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(authorizationResult.Error!);
            }

            var inviteCode = await inviteCodeRepository.GetActiveByGroupThreadIdAsync(request.GroupThreadId, cancellationToken, now);
            if(inviteCode is not null)
            {
                logger.LogInformation("Invite code already exists for group thread {GroupThreadId}", request.GroupThreadId);
                return ApplicationResult<InviteCodeResponseDto>.Success(mapper.Map<InviteCodeResponseDto>(inviteCode));
            }

            var threadType = await threadTypeRepository.GetByIdAsync(thread.ThreadTypeId, cancellationToken);
            if (threadType is null)
            {
                logger.LogError(
                    "Required group thread type with id {ThreadTypeId} was not found.",
                    thread.ThreadTypeId);

                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(new InternalServerError("Required group thread type is missing."));
            }

            var createInvitationCodeResult = InviteCode.CreateForGroup(
                request.GroupThreadId,
                userContext.UserId.Value,
                threadType.InviteCodeMaxUses,
                now.AddMinutes(threadType.InviteCodeLifetimeMinutes));
           
            if (createInvitationCodeResult.IsFailure)
            {
                logger.LogInformation(
                    "Failed to create invite code for group thread with ID {GroupThreadId} by profile with ID {ProfileId}. Code: {Reason}",
                    request.GroupThreadId,
                    userContext.UserId.Value,
                    createInvitationCodeResult.Error!.Code);

                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(createInvitationCodeResult.Error!.ToApplicationError());
            }

            await inviteCodeRepository.CreateAsync(createInvitationCodeResult.Value!);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "Created invite code with ID {InviteCodeId} for group thread with ID {GroupThreadId} by user with ID {UserId}.",
                createInvitationCodeResult.Value!.Id,
                request.GroupThreadId,
                userContext.UserId);

            return ApplicationResult<InviteCodeResponseDto>
                .Success(mapper.Map<InviteCodeResponseDto>(createInvitationCodeResult.Value));
        }
    }
}
