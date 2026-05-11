using PiggyApp.Backend.Shared.Results.Application.Errors.Abstractions;
using PiggyApp.Backend.Shared.Results.Domain.Errors;

namespace PiggyApp.Backend.Shared.Results.Application.Errors
{
    internal class UnknownProblem : ApplicationErrorBase
    {
        public override string Name => "Unknown problem";
        public override int Status => 500;

        public UnknownProblem(string message) : base(message) { }
    }
}
