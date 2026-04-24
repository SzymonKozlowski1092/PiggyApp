using AutoMapper;
using MediatR;
using PiggyApp.Frontend.Contracts.Auth.Requests;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Common.Result;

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
                var error = result.ErrorResponse;

                if (error?.Errors?.Any() == true)
                {
                    var validationMessage = string.Join(
                        Environment.NewLine,
                        error.Errors.Select(x =>
                            $"{x.Key}: {string.Join(", ", x.Value)}"));

                    return Result<string>.Failure(validationMessage);
                }

                return Result<string>.Failure(
                    error?.Detail ?? "Unexpected error occurred :(");
            }

            return Result<string>.Success(result.Data!.Message);
        }
    }
}
