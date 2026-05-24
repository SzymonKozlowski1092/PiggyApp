using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Identity.Application.Abstractions.Authentication;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;

namespace PiggyApp.Identity.Application.Authentication.Commands.RefreshSessionCommand
{
    internal class RefreshSessionCommandHandler(
        ISessionsRepository sessionsRepository,
        IRefreshTokenService refreshTokenService,
        IUsersRepository usersRepository,
        IJwtTokenService jwtTokenService,
        IAuthTokensConfiguration authTokensConfiguration,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        ILogger<RefreshSessionCommandHandler> logger) : IRequestHandler<RefreshSessionCommand, ApplicationResult<AuthResponseDto>>
    {
        public async Task<ApplicationResult<AuthResponseDto>> Handle(RefreshSessionCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling RefreshSessionCommand");

            var now = dateTimeProvider.UtcNow;

            var existingSession = await sessionsRepository
                .GetByRefreshTokenHash(refreshTokenService.ComputeHash(request.RefreshToken), cancellationToken);
            if (existingSession is null || 
                existingSession.RevokedAt is not null ||
                existingSession.ExpiresAt <= now) 
            {
                logger.LogWarning("Session for provided refresh token was not found, revoked, or expired.");
                return ApplicationResult<AuthResponseDto>.Failure(new Unauthorized("Invalid refresh token"));
            }
            var user = await usersRepository.GetByIdAsync(existingSession.UserId, cancellationToken);
            if(user is null)
            {
                logger.LogWarning("Not found user for requested existingSession");
                return ApplicationResult<AuthResponseDto>.Failure(new Unauthorized("Invalid refresh token"));
            }

            var refreshToken = refreshTokenService.GenerateRefreshToken();
            var accessToken = jwtTokenService.GenerateAccessToken(user);

            var newSession = new Session
            {
                UserId = user.Id,
                RefreshTokenHash = refreshTokenService.ComputeHash(refreshToken),
                ClientType = existingSession.ClientType,
                DeviceId = existingSession.DeviceId,
                CreatedAt = now,
                ExpiresAt = now.AddDays(authTokensConfiguration.RefreshTokenExpirationDays),
                LastUsedAt = now,
                IpAddress = existingSession.IpAddress,
                UserAgent = existingSession.UserAgent,
            };
            await sessionsRepository.CreateSessionAsync(newSession, cancellationToken);

            existingSession.RevokedAt = now;
            existingSession.LastUsedAt = now;
            existingSession.ReplacedBySessionId = newSession.Id;

            logger.LogInformation("Successfully rotated refresh token for session {SessionId}", existingSession.Id);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult<AuthResponseDto>.Success(new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAt = now.AddMinutes(authTokensConfiguration.AccessTokenExpirationMinutes),
                RefreshTokenExpiresAt = newSession.ExpiresAt,
                SessionId = newSession.Id,
            });
        }
    }
}
