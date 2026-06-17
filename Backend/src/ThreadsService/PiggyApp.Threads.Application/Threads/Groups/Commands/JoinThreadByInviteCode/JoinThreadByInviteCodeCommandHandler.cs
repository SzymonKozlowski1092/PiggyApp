using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.Abstractions.Services.GrpcClients;
using PiggyApp.Threads.Application.Threads.Dtos.Responses;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Application.Threads.Groups.Commands.JoinThreadByInviteCode
{
    internal sealed class JoinThreadByInviteCodeCommandHandler(
        IInviteCodeRepository inviteCodeRepository,
        IThreadRepository threadRepository,
        IUnitOfWork unitOfWork,
        IUserContext userContext,
        IProfileService profileService,
        IDateTimeProvider dateTimeProvider,
        ILogger<JoinThreadByInviteCodeCommandHandler> logger) : IRequestHandler<JoinThreadByInviteCodeCommand, ApplicationResult>
    {
        public async Task<ApplicationResult> Handle(JoinThreadByInviteCodeCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {command}", nameof(JoinThreadByInviteCodeCommand));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning("Unauthorized attempt to use a invite code");
                return ApplicationResult<ThreadPreviewResponseDto>
                    .Failure(new Unauthorized("You do not have permission to perform this operation."));
            }

            var getUserProfileResult = await profileService.GetProfileByUserId(userContext.UserId.Value.ToString("N"), cancellationToken);
            if(getUserProfileResult.IsFailure)
            {
                logger.LogInformation("Failed to fetch user profile: {userId}", userContext.UserId.Value);
                return ApplicationResult.Failure(getUserProfileResult.Error!);
            }

            var codeResult = InviteCodeValue.Create(request.InviteCode);
            if (codeResult.IsFailure)
            {
                return codeResult.ToFailureApplicationResult();
            }
            var inviteCode = await inviteCodeRepository.GetByCodeAsync(codeResult.Value!, cancellationToken);
            if (inviteCode is null)
            {
                logger.LogInformation("Not found invite code: {code}", request.InviteCode);
                return ApplicationResult.Failure(new NotFound($"Not found code: {request.InviteCode}"));
            }

            var codeCanBeUsed = inviteCode.CanBeUsed(dateTimeProvider.UtcNow);
            if (codeCanBeUsed.IsFailure)
            {
                logger.LogInformation("Invite code: {code} has expired", request.InviteCode);
                return ApplicationResult.Failure(new Gone("Invite code has expired"));
            }

            var useResult = inviteCode.Use(dateTimeProvider.UtcNow);
            if (useResult.IsFailure)
            {
                logger.LogInformation("CODE: {code} || MESSAGE: {message}", useResult.Error!.Code, useResult.Error.Message);
                return useResult.ToFailureApplicationResult();
            }

            var thread = await threadRepository.GetByIdWithMembersAsync(inviteCode.ThreadId, cancellationToken);
            if(thread is null)
            {
                logger.LogError(
                    "User: {userId}, uses code: {code}, to join unexisting thread: {threadId}",
                    userContext.UserId.Value,
                    request.InviteCode,
                    inviteCode.ThreadId);
                return ApplicationResult.Failure(new InternalServerError("Invite code target does not exist."));
            }

            var addMemberResult = thread.AddMember(
                getUserProfileResult.Data!.Username,
                ThreadMemberRoleConstants.MemberId,
                userContext.UserId.Value,
                dateTimeProvider.UtcNow);
            if (addMemberResult.IsFailure) 
            {
                logger.LogInformation("CODE: {code} | MESSAGE: {message}", addMemberResult.Error!.Code, addMemberResult.Error.Message);
                return addMemberResult.ToFailureApplicationResult();
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult.Success();
        }
    }
}
