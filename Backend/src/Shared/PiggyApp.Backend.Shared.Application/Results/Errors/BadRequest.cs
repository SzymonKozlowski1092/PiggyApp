using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public class BadRequest : ApplicationErrorBase
    {
        public override string Name => "BadRequest";
        public override int Status => 400;

        public BadRequest(string message) : base(message) { }
    }
}
