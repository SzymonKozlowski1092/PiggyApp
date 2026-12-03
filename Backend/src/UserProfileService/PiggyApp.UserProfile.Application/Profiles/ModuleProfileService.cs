using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Abstractions.Communication.UserProfileService.Models.Profiles;
using PiggyApp.Shared.Abstractions.Communication.UserProfileService.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.UserProfile.Application.Profiles.Queries.GetProfileById;

namespace PiggyApp.UserProfile.Application.Profiles;

internal sealed class ModuleProfileService(ISender sender, ILogger<ModuleProfileService> logger) : IProfileService
{
    public async Task<ApplicationResult<ProfilePreviewResponse>> GetProfileByUserIdAsync(
        Guid userId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        try
        {
            var result = await sender.Send(new GetProfileByIdQuery(userId), ct);
            if (result.IsFailure)
                return ApplicationResult<ProfilePreviewResponse>.Failure(result.Error!);

            return result.Data is { } profile
                ? ApplicationResult<ProfilePreviewResponse>.Success(new(profile.UserId, profile.Username))
                : ApplicationResult<ProfilePreviewResponse>.Failure(
                    new InternalServerError("Something goes wrong, sorry :("));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not look up profile for user {UserId}.", userId);
            return ApplicationResult<ProfilePreviewResponse>.Failure(new InternalServerError("Something went wrong"));
        }
    }
}
