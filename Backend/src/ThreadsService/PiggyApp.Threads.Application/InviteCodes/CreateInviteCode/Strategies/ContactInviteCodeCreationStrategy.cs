using AutoMapper;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.InviteCodes.CreateInviteCode.Strategies
{
    internal sealed class ContactInviteCodeCreationStrategy(
        IInviteCodeRepository inviteCodeRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
        : InviteCodeCreationStrategy(inviteCodeRepository, unitOfWork, mapper)
    {
        public override ThreadTypeFilter SupportedThreadType => ThreadTypeFilter.Contact;

        public override async Task<ApplicationResult<InviteCodeResponseDto>> CreateAsync(
            CreateInviteCodeCommand request,
            Guid creatorId,
            ThreadType threadType,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.CurrencyCode))
            {
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new UnprocessableEntity("Currency code is required for a contact invite code."));
            }

            var normalizedCurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant();
            var activeInviteCode = await InviteCodeRepository.GetActiveContactCodeByCreatorIdAsync(
                creatorId,
                cancellationToken,
                now);
            if (activeInviteCode?.CurrencyCode?.Value == normalizedCurrencyCode)
            {
                return ApplicationResult<InviteCodeResponseDto>.Success(
                    Mapper.Map<InviteCodeResponseDto>(activeInviteCode));
            }

            if (activeInviteCode is not null)
            {
                var revokeResult = activeInviteCode.Revoke(now);
                if (revokeResult.IsFailure)
                {
                    return revokeResult.ToFailureApplicationResult<InviteCodeResponseDto>();
                }
            }

            var createInviteCodeResult = InviteCode.CreateForContact(
                creatorId,
                normalizedCurrencyCode,
                threadType.InviteCodeMaxUses,
                now.AddMinutes(threadType.InviteCodeLifetimeMinutes),
                now);

            return await PersistAsync(createInviteCodeResult, cancellationToken);
        }
    }
}
