using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public sealed class ValidationError(string message, IReadOnlyDictionary<string, string[]> errors)
        : ApplicationErrorBase(message)
    {
        public override string Name => "Validation error";
        public override int Status => 400;

        public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
    }
}
