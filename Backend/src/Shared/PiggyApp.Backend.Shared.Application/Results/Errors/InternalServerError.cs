using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public class InternalServerError(string message) : ApplicationErrorBase(message)
    {
        public override string Name => "Unknown problem";
        public override int Status => 500;
    }
}
