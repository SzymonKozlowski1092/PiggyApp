using PiggyApp.Application.Common.Results.CommandErrors.Abstractions;

namespace PiggyApp.Application.Common.Results.CommandErrors.Errors
{
    public sealed class ValidationCommandError : CommandErrorBase
    {
        public override string Name => "Validation error";
        public override int Status => 400;

        public IReadOnlyDictionary<string, string[]> Errors { get; }
        public ValidationCommandError(string message, IReadOnlyDictionary<string, string[]> errors)
            : base(message)
        {
            Errors = errors;
        }
    }
}
