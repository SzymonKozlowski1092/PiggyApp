using PiggyApp.Identity.Application.Common.Results.CommandErrors.Abstractions;

namespace PiggyApp.Identity.Application.Common.Results.CommandErrors.Errors
{
    public class BadRequest : CommandErrorBase
    {
        public override string Name => "BadRequest";
        public override int Status => 400;

        public BadRequest(string message) : base(message) { }
    }
}
