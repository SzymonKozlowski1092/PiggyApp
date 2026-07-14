using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.InviteCodes.GetActiveContactInviteCode
{
    internal sealed class GetActiveContactInviteCodeQueryHandler(
        IInviteCodeRepository inviteCodeRepository,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        IMapper mapper,
        ILogger<GetActiveContactInviteCodeQueryHandler> logger)
        : IRequestHandler<GetActiveContactInviteCodeQuery, ApplicationResult<InviteCodeResponseDto>>
    {
        public async Task<ApplicationResult<InviteCodeResponseDto>> Handle(
            GetActiveContactInviteCodeQuery request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {QueryName}", nameof(GetActiveContactInviteCodeQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning("Unauthorized attempt to get an active contact invite code");
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new Unauthorized("User must be authenticated to get an invite code."));
            }

            var inviteCode = await inviteCodeRepository.GetActiveContactCodeByCreatorIdAsync(
                userContext.UserId.Value,
                cancellationToken,
                dateTimeProvider.UtcNow);
            if (inviteCode is null)
            {
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new NotFound("Active contact invite code was not found."));
            }

            return ApplicationResult<InviteCodeResponseDto>.Success(
                mapper.Map<InviteCodeResponseDto>(inviteCode));
        }
    }
}
