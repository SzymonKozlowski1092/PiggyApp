using AutoMapper;
using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.InviteCodes.CreateInviteCode.Strategies
{
    internal abstract class InviteCodeCreationStrategy(
        IInviteCodeRepository inviteCodeRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IInviteCodeCreationStrategy
    {
        protected IInviteCodeRepository InviteCodeRepository { get; } = inviteCodeRepository;
        protected IMapper Mapper { get; } = mapper;

        public abstract ThreadTypeFilter SupportedThreadType { get; }

        public abstract Task<ApplicationResult<InviteCodeResponseDto>> CreateAsync(
            CreateInviteCodeCommand request,
            Guid creatorId,
            ThreadType threadType,
            DateTimeOffset now,
            CancellationToken cancellationToken);

        protected async Task<ApplicationResult<InviteCodeResponseDto>> PersistAsync(
            DomainResult<InviteCode> createInviteCodeResult,
            CancellationToken cancellationToken)
        {
            if (createInviteCodeResult.IsFailure)
            {
                return createInviteCodeResult.ToFailureApplicationResult<InviteCodeResponseDto>();
            }

            await InviteCodeRepository.CreateAsync(
                createInviteCodeResult.Value!,
                cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult<InviteCodeResponseDto>.Success(
                Mapper.Map<InviteCodeResponseDto>(createInviteCodeResult.Value));
        }
    }
}
