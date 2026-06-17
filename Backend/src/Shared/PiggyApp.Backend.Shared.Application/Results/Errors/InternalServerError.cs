using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public class InternalServerError : ApplicationErrorBase
    {
        public override string Name => "Unknown problem";
        public override int Status => 500;

        public InternalServerError(string message) : base(message) { }
    }
}
