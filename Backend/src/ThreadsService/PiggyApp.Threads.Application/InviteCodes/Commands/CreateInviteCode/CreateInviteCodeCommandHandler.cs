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

namespace PiggyApp.Threads.Application.InviteCodes.Commands.CreateInviteCode
{
    internal sealed class CreateInviteCodeCommandHandler(
        IThreadRepository threadRepository,
        IInviteCodeRepository inviteCodeRepository,
        IThreadTypeRepository threadTypeRepository,
        IThreadAuthorizationService threadAuthorizationService,
        IUserContext userContext,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IDateTimeProvider dateTimeProvider,
        ILogger<CreateInviteCodeCommandHandler> logger) : IRequestHandler<CreateInviteCodeCommand, ApplicationResult<InviteCodeResponseDto>>
        
    {
        public async Task<ApplicationResult<InviteCodeResponseDto>> Handle(CreateInviteCodeCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation($"Handling {nameof(CreateInviteCodeCommand)}");

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue) 
            {
                logger.LogWarning(
                    "Unauthorized attempt to create invite code. IsAuthenticated: {IsAuthenticated}, UserId: {UserId}",
                    userContext.IsAuthenticated,
                    userContext.UserId);

                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(new Unauthorized("User must be authenticated to create an invite code."));
            }

            var thread = await threadRepository.GetByIdAsync(request.ThreadId);
            if(thread is null)
            {
                logger.LogInformation("Not found thread: {threadId}", request.ThreadId);
                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(new NotFound($"Not found thread: {request.ThreadId}"));
            }

            var authorizationResult = await threadAuthorizationService.RequireAnyRoleAsync(
                request.ThreadId,
                userContext.UserId.Value,
                [ThreadMemberRoleConstants.OwnerId, ThreadMemberRoleConstants.AdminId],
                cancellationToken);
            if (authorizationResult.IsFailure)
            {
                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(authorizationResult.Error!);
            }

            var inviteCode = await inviteCodeRepository.GetActiveByThreadIdAsync(request.ThreadId, cancellationToken, dateTimeProvider.UtcNow);
            if(inviteCode is not null)
            {
                logger.LogInformation("Code already exists for thread: {threadId}", request.ThreadId);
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

            var createInvitationCodeResult = InviteCode.Create(
                request.ThreadId,
                thread.ThreadTypeId,
                userContext.UserId.Value,
                threadType.InviteCodeMaxUses,
                dateTimeProvider.UtcNow.AddMinutes(threadType.InviteCodeLifetimeMinutes));
           
            if (createInvitationCodeResult.IsFailure)
            {
                logger.LogInformation(
                    "Failed to create invite code for group thread with id {ThreadId} by profile with id {ProfileId}. Code: {Reason}",
                    request.ThreadId,
                    userContext.UserId.Value,
                    createInvitationCodeResult.Error!.Code);

                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(createInvitationCodeResult.Error!.ToApplicationError());
            }

            await inviteCodeRepository.CreateAsync(createInvitationCodeResult.Value!);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "Created invite code with id {InviteCodeId} for group thread with id {ThreadId} by user with id {UserId}.",
                createInvitationCodeResult.Value!.Id,
                request.ThreadId,
                userContext.UserId);

            return ApplicationResult<InviteCodeResponseDto>
                .Success(mapper.Map<InviteCodeResponseDto>(createInvitationCodeResult.Value));
        }
    }
}
