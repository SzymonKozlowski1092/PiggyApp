using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Services.Abstractions;
using PiggyApp.Identity.Application.Abstractions.Authentication;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Domain.Repositories;

namespace PiggyApp.Identity.Application.Authentication.Commands.Logout
{
    internal class LogoutCommandHandler(
        ISessionsRepository sessionsRepository,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IUserContext userContext,
        ILogger<LogoutCommandHandler> logger) : IRequestHandler<LogoutCommand, ApplicationResult>
    {
        public async Task<ApplicationResult> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling LogoutCommand for deviceId: {deviceId}", request.DeviceId);

            if (!userContext.IsAuthenticated || userContext.UserId is null)
            {
                logger.LogWarning("Unauthenticated user attempted to execute Logout on device: {id}", request.DeviceId);
                ApplicationResult.Failure(new Unauthorized("Forbidden"));
            }

            var session = await sessionsRepository.GetActiveByDeviceId(request.DeviceId, cancellationToken);
            if (session is null)
            {
                logger.LogInformation("Session for deviceId: {deviceId} not found", request.DeviceId);
                return ApplicationResult.Success();
            }

            if(userContext.UserId != session.UserId)
            {
                logger.LogWarning(
                    "User {userId} attempted to revoke session for deviceId: {deviceId} owned by another user",
                    userContext.UserId,
                    request.DeviceId);
                return ApplicationResult.Failure(new Unauthorized("Something went wrong :("));
            }

            var now = dateTimeProvider.UtcNow;

            session.RevokedAt = now;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Session for deviceId: {deviceId} revoked at {revokedAt}", request.DeviceId, now);
            return ApplicationResult.Success();
        }
    }
}
