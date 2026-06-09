using AutoMapper;
using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Profile;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Requests;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Profile.Commands.CreateProfile
{
    internal class CreateProfileCommandHandler(
        IProfileApiClient profileApiClient,
        ISecureStorageService secureStorageService) : IRequestHandler<CreateProfileCommand, Result<ProfileResponseDto>>
    {
        public async Task<Result<ProfileResponseDto>> Handle(CreateProfileCommand command, CancellationToken cancellationToken)
        {
            var request = new CreateProfileRequestDto(
                (await secureStorageService.GetUserIdAsync()).Value, 
                command.Username, 
                command.AvatarUrl);

            var result = await profileApiClient.CreateAsync(request, cancellationToken);
            if (!result.IsSuccess)
            {
                if (result.BuildValidationMessage(out var validationErrorsMessage))
                {
                    return Result<ProfileResponseDto>.Failure(
                        new AppError(400, validationErrorsMessage));
                }
                return Result<ProfileResponseDto>.Failure(
                    new AppError(
                        result.ErrorResponse?.Status ?? -1, 
                        result.ErrorResponse?.Detail ?? "An error occurred while creating the profile."));
            }

            return Result<ProfileResponseDto>.Success(result.Data!);
        }
    }
}
