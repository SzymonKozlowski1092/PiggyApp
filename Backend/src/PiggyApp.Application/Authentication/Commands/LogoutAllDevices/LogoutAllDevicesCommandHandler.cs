using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Application.Abstractions;
using PiggyApp.Application.Abstractions.Authentication;
using PiggyApp.Application.Abstractions.Persistence;
using PiggyApp.Application.Common.Results;
using PiggyApp.Application.Common.Results.CommandErrors.Errors;
using PiggyApp.Domain.Repositories;

namespace PiggyApp.Application.Authentication.Commands.LogoutAllDevices
{
    internal class LogoutAllDevicesCommandHandler(
        IUserContext userContext,
        ISessionsRepository sessionsRepository,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        ILogger<LogoutAllDevicesCommandHandler> logger) : IRequestHandler<LogoutAllDevicesCommand, CommandResult>
    {
        public async Task<CommandResult> Handle(LogoutAllDevicesCommand request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated || userContext.UserId is null)
            {
                logger.LogWarning("Unauthenticated user attempted to execute LogoutAllDevicesCommand");
                return CommandResult.Failure(new Unauthorized("Unauthorized"));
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

            return CommandResult.Success();
        }
    }
}
