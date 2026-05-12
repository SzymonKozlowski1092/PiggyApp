using PiggyApp.Backend.Shared.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Results.Errors
{
    public sealed class ValidationError : ApplicationErrorBase
    {
        public override string Name => "Validation error";
        public override int Status => 400;

        public IReadOnlyDictionary<string, string[]> Errors { get; }
        public ValidationError(string message, IReadOnlyDictionary<string, string[]> errors)
            : base(message)
        {
            Errors = errors;
        }
    }
}
