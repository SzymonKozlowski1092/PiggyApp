using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.InviteCodes.UseInviteCode.Strategies;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Application.InviteCodes.UseInviteCode
{
    internal sealed class UseInviteCodeCommandHandler(
        IEnumerable<IInviteCodeUsageStrategy> strategies,
        IInviteCodeRepository inviteCodeRepository,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        ILogger<UseInviteCodeCommandHandler> logger)
        : IRequestHandler<UseInviteCodeCommand, ApplicationResult>
    {
        private readonly IReadOnlyDictionary<ThreadTypeFilter, IInviteCodeUsageStrategy> _strategies =
            strategies.ToDictionary(strategy => strategy.SupportedThreadType);

        public async Task<ApplicationResult> Handle(
            UseInviteCodeCommand request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {CommandName}", nameof(UseInviteCodeCommand));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning("Unauthorized attempt to use an invite code");
                return ApplicationResult.Failure(
                    new Unauthorized("User must be authenticated to use an invite code."));
            }

            var codeResult = InviteCodeValue.Create(request.InviteCode);
            if (codeResult.IsFailure)
            {
                return codeResult.ToFailureApplicationResult();
            }

            var inviteCode = await inviteCodeRepository.GetByCodeAsync(
                codeResult.Value!,
                cancellationToken);
            if (inviteCode is null)
            {
                return ApplicationResult.Failure(
                    new NotFound($"Invite code '{request.InviteCode}' was not found."));
            }

            var now = dateTimeProvider.UtcNow;
            var canBeUsedResult = inviteCode.CanBeUsed(now);
            if (canBeUsedResult.IsFailure)
            {
                return ApplicationResult.Failure(
                    new Gone("Invite code has expired or is no longer active."));
            }

            var threadType = (ThreadTypeFilter)inviteCode.ThreadTypeId;
            if (!_strategies.TryGetValue(threadType, out var strategy))
            {
                logger.LogError(
                    "Invite code usage strategy for thread type ID {ThreadTypeId} was not found",
                    inviteCode.ThreadTypeId);
                return ApplicationResult.Failure(
                    new UnprocessableEntity("Unsupported invite code thread type."));
            }

            return await strategy.UseAsync(
                inviteCode,
                userContext.UserId.Value,
                now,
                cancellationToken);
        }
    }
}
