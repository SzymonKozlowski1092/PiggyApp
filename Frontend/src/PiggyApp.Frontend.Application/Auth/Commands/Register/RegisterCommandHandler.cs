using AutoMapper;
using MediatR;
using PiggyApp.Frontend.Contracts.Auth.Requests;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;

namespace PiggyApp.Frontend.Application.Auth.Commands.Register
{
    internal sealed class RegisterCommandHandler(
        IAuthApiClient apiClient,
        IMapper mapper) : IRequestHandler<RegisterCommand, Result<string>>
    {
        public async Task<Result<string>> Handle(RegisterCommand command, CancellationToken cancellationToken)
        {
            var registerRequest = mapper.Map<RegisterRequest>(command);

            var result = await apiClient.RegisterAsync(registerRequest, cancellationToken);
            if (!result.IsSuccess)
            {
                if(result.BuildValidationMessage(out var validationErrorMessage))
                {
                    return Result<string>.Failure(new AppError(400, validationErrorMessage));
                }
                return Result<string>.Failure(
                    new AppError(
                        result.ErrorResponse?.Status ?? -1, 
                        result.ErrorResponse?.Detail ?? "Unexpected error occurred :("));
            }

            return Result<string>.Success(result.Data!.Message);
        }
    }
}
