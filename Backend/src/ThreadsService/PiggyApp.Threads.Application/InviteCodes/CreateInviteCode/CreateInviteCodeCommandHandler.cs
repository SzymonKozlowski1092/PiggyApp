using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.InviteCodes.CreateInviteCode.Strategies;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.InviteCodes.CreateInviteCode
{
    internal sealed class CreateInviteCodeCommandHandler(
        IEnumerable<IInviteCodeCreationStrategy> strategies,
        IThreadTypeRepository threadTypeRepository,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        ILogger<CreateInviteCodeCommandHandler> logger)
        : IRequestHandler<CreateInviteCodeCommand, ApplicationResult<InviteCodeResponseDto>>
    {
        private readonly IReadOnlyDictionary<ThreadTypeFilter, IInviteCodeCreationStrategy> _strategies =
            strategies.ToDictionary(strategy => strategy.SupportedThreadType);

        public async Task<ApplicationResult<InviteCodeResponseDto>> Handle(
            CreateInviteCodeCommand request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Handling {CommandName} for thread type {ThreadType}",
                nameof(CreateInviteCodeCommand),
                request.ThreadType);

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning("Unauthorized attempt to create an invite code");
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new Unauthorized("User must be authenticated to create an invite code."));
            }

            if (!_strategies.TryGetValue(request.ThreadType, out var strategy))
            {
                logger.LogWarning(
                    "Invite code creation strategy for thread type {ThreadType} was not found",
                    request.ThreadType);
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new UnprocessableEntity("Unsupported thread type."));
            }

            var threadType = await threadTypeRepository.GetByIdAsync(
                (int)request.ThreadType,
                cancellationToken);
            if (threadType is null)
            {
                logger.LogError(
                    "Required thread type with ID {ThreadTypeId} was not found",
                    (int)request.ThreadType);
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new InternalServerError("Required thread type is missing."));
            }

            return await strategy.CreateAsync(
                request,
                userContext.UserId.Value,
                threadType,
                dateTimeProvider.UtcNow,
                cancellationToken);
        }
    }
}
