using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public class BadRequest(string message) : ApplicationErrorBase(message)
    {
        public override string Name => "BadRequest";
        public override int Status => 400;
    }
}
