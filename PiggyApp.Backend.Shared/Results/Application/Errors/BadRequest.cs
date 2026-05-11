using PiggyApp.Backend.Shared.Results.Application.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Results.Application.Errors
{
    public class BadRequest : ApplicationErrorBase
    {
        public override string Name => "BadRequest";
        public override int Status => 400;

        public BadRequest(string message) : base(message) { }
    }
}
