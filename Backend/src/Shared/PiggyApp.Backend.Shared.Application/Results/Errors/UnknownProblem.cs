using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    internal class UnknownProblem : ApplicationErrorBase
    {
        public override string Name => "Unknown problem";
        public override int Status => 500;

        public UnknownProblem(string message) : base(message) { }
    }
}
