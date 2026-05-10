using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Identity.Application.Abstractions;
using PiggyApp.Identity.Application.Abstractions.Authentication;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Common.Results;
using PiggyApp.Identity.Application.Common.Results.CommandErrors.Errors;
using PiggyApp.Identity.Domain.Repositories;

namespace PiggyApp.Identity.Application.Authentication.Commands.Logout
{
    internal class LogoutCommandHandler(
        ISessionsRepository sessionsRepository,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IUserContext userContext,
        ILogger<LogoutCommandHandler> logger) : IRequestHandler<LogoutCommand, CommandResult>
    {
        public async Task<CommandResult> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling LogoutCommand for deviceId: {deviceId}", request.DeviceId);

            if (!userContext.IsAuthenticated || userContext.UserId is null)
            {
                logger.LogWarning("Unauthenticated user attempted to execute Logout on device: {id}", request.DeviceId);
                CommandResult.Failure(new Unauthorized("Unauthorized"));
            }

            var session = await sessionsRepository.GetActiveByDeviceId(request.DeviceId, cancellationToken);
            if (session is null)
            {
                logger.LogInformation("Session for deviceId: {deviceId} not found", request.DeviceId);
                return CommandResult.Success();
            }

            if(userContext.UserId != session.UserId)
            {
                logger.LogWarning(
                    "User {userId} attempted to revoke session for deviceId: {deviceId} owned by another user",
                    userContext.UserId,
                    request.DeviceId);
                return CommandResult.Failure(new Unauthorized("Something went wrong :("));
            }

            var now = dateTimeProvider.UtcNow;

            session.RevokedAt = now;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Session for deviceId: {deviceId} revoked at {revokedAt}", request.DeviceId, now);
            return CommandResult.Success();
        }
    }
}
