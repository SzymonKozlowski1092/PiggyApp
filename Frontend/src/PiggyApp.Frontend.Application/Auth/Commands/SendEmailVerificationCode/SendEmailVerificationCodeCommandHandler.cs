using AutoMapper;
using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Auth.Requests;

namespace PiggyApp.Frontend.Application.Auth.Commands.SendEmailVerificationCode
{
    internal sealed class SendEmailVerificationCodeCommandHandler(
        IAuthApiClient authApiClient,
        IMapper mapper) : IRequestHandler<SendEmailVerificationCodeCommand, Result<string>>
    {
        public async Task<Result<string>> Handle(SendEmailVerificationCodeCommand request, CancellationToken cancellationToken)
        {
            var apiRequestBody = mapper.Map<SendEmailVerificationCodeRequest>(request);
            var response = await authApiClient.SendEmailVerificationCodeAsync(apiRequestBody, cancellationToken);
            if (!response.IsSuccess)
            {
                return Result<string>.Failure(
                    new AppError(
                        response.ErrorResponse?.Status ?? -1, 
                        response.ErrorResponse?.Detail ?? "Unexpected error occured, try again later :("));
            }

            return Result<string>.Success(response.Data!.Message);
        }
    }
}
