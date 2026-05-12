using PiggyApp.Backend.Shared.Results.Domain.Errors;
using PiggyApp.Backend.Shared.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Results.Errors
{
    internal class UnknownProblem : ApplicationErrorBase
    {
        public override string Name => "Unknown problem";
        public override int Status => 500;

        public UnknownProblem(string message) : base(message) { }
    }
}
