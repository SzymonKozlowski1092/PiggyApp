using FluentValidation;
using MediatR;
using PiggyApp.Backend.Shared.Results.Application;
using PiggyApp.Backend.Shared.Results.Application.Errors;
using PiggyApp.Backend.Shared.Results.Application.Errors.Abstractions;

namespace PiggyApp.Identity.Application.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);

            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(e => e is not null)
                .ToList();

            if (failures.Count == 0)
                return await next();

            var errors = failures
                .GroupBy(x => x.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.ErrorMessage).Distinct().ToArray()
                );

            var validationError = new ValidationError(
                "Request validation failed.",
                errors
            );

            return CreateValidationResponse(validationError);
        }

        private static TResponse CreateValidationResponse(ValidationError error)
        {
            if (typeof(TResponse) == typeof(ApplicationResult))
            {
                return (TResponse)(object)ApplicationResult.Failure(error);
            }

            if (typeof(TResponse).IsGenericType &&
                typeof(TResponse).GetGenericTypeDefinition() == typeof(ApplicationResult<>))
            {
                var responseType = typeof(TResponse);
                var method = responseType.GetMethod(nameof(ApplicationResult<object>.Failure), new[] { typeof(IApplicationError) });

                if (method is not null)
                {
                    var result = method.Invoke(null, new object[] { error });
                    return (TResponse)result!;
                }
            }

            throw new InvalidOperationException(
                $"Response type {typeof(TResponse).Name} is have to be ApplicationResult or ApplicationResult<T>.");
        }
    }
}