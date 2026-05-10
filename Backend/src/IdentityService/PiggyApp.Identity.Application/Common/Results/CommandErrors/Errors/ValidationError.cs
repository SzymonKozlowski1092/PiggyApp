using PiggyApp.Identity.Application.Common.Results.CommandErrors.Abstractions;

namespace PiggyApp.Identity.Application.Common.Results.CommandErrors.Errors
{
    public sealed class ValidationError : CommandErrorBase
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
