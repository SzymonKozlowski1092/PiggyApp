using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.InviteCodes.Commands.CreateContactInviteCode
{
    internal sealed class CreateContactInviteCodeCommandHandler(
        IInviteCodeRepository inviteCodeRepository,
        IThreadTypeRepository threadTypeRepository,
        IUnitOfWork unitOfWork,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        IMapper mapper,
        ILogger<CreateContactInviteCodeCommandHandler> logger) : IRequestHandler<CreateContactInviteCodeCommand, ApplicationResult<InviteCodeResponseDto>>
    {
        public async Task<ApplicationResult<InviteCodeResponseDto>> Handle(
            CreateContactInviteCodeCommand request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {CommandName}", nameof(CreateContactInviteCodeCommand));
            
            var now = dateTimeProvider.UtcNow;

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning("Unauthorized attempt to create a contact invite code");
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new Unauthorized("User must be authenticated to create a contact invite code."));
            }

            var activeInviteCode = await inviteCodeRepository.GetActiveContactByCreatorIdAsync(
                userContext.UserId.Value,
                cancellationToken,
                now);
            if (activeInviteCode?.CurrencyCode?.Value == request.CurrencyCode)
            {
                return ApplicationResult<InviteCodeResponseDto>.Success(
                    mapper.Map<InviteCodeResponseDto>(activeInviteCode));
            }

            if (activeInviteCode is not null)
            {
                var revokeResult = activeInviteCode.Revoke(now);
                if (revokeResult.IsFailure)
                {
                    return revokeResult.ToFailureApplicationResult<InviteCodeResponseDto>();
                }
            }

            var threadType = await threadTypeRepository.GetByIdAsync(
                ThreadTypeConstants.ContactId,
                cancellationToken);
            if (threadType is null)
            {
                logger.LogError(
                    "Required contact thread type with id {ThreadTypeId} was not found",
                    ThreadTypeConstants.ContactId);
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new InternalServerError("Required contact thread type is missing."));
            }

            var createInviteCodeResult = InviteCode.CreateForContact(
                userContext.UserId.Value,
                request.CurrencyCode,
                threadType.InviteCodeMaxUses,
                now.AddMinutes(threadType.InviteCodeLifetimeMinutes),
                now);
            if (createInviteCodeResult.IsFailure)
            {
                return createInviteCodeResult.ToFailureApplicationResult<InviteCodeResponseDto>();
            }

            await inviteCodeRepository.CreateAsync(createInviteCodeResult.Value!, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult<InviteCodeResponseDto>.Success(
                mapper.Map<InviteCodeResponseDto>(createInviteCodeResult.Value));
        }
    }
}
