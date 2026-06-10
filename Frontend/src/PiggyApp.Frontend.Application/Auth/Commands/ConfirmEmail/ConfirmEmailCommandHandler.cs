using AutoMapper;
using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Auth.Requests;

namespace PiggyApp.Frontend.Application.Auth.Commands.ConfirmEmail
{
    internal sealed class ConfirmEmailCommandHandler(
        IAuthApiClient authApiClient, 
        IMapper mapper) : IRequestHandler<ConfirmEmailCommand, Result<string>>
    {
        public async Task<Result<string>> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var apiRequest = mapper.Map<ConfirmEmailRequest>(request);
            
            var apiResponse = await authApiClient.ConfirmEmailAsync(apiRequest, cancellationToken);
            if (!apiResponse.IsSuccess)
            {
                return Result<string>.Failure(
                    apiResponse.ToAppError("Nie udało się potwierdzić adresu email. Spróbuj ponownie za chwilę."));
            }

            return Result<string>.Success(apiResponse.Data!.Message);
        }
    }
}
