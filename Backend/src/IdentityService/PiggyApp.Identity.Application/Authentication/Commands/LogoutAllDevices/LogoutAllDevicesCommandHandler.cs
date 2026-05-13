using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Identity.Application.Abstractions.Authentication;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Services.Abstractions;

namespace PiggyApp.Identity.Application.Authentication.Commands.LogoutAllDevices
{
    internal class LogoutAllDevicesCommandHandler(
        IUserContext userContext,
        ISessionsRepository sessionsRepository,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        ILogger<LogoutAllDevicesCommandHandler> logger) : IRequestHandler<LogoutAllDevicesCommand, ApplicationResult>
    {
        public async Task<ApplicationResult> Handle(LogoutAllDevicesCommand request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated || userContext.UserId is null)
            {
                logger.LogWarning("Unauthenticated user attempted to execute LogoutAllDevicesCommand");
                return ApplicationResult.Failure(new Unauthorized("Forbidden"));
            }

            logger.LogInformation("Handling {command} for userId: {id}", 
                nameof(LogoutAllDevicesCommand),
                userContext.UserId);

            var now = dateTimeProvider.UtcNow;  

            var sessions = await sessionsRepository.GetAllActiveByUserId(userContext.UserId.Value, cancellationToken);
            sessions.ForEach(session => session.RevokedAt = now);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "Revoked {count} active sessions for userId: {userId}",
                sessions.Count,
                userContext.UserId);

            return ApplicationResult.Success();
        }
    }
}
