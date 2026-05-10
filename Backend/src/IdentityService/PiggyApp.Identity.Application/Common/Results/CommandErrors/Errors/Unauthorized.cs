using PiggyApp.Identity.Application.Common.Results.CommandErrors.Abstractions;

namespace PiggyApp.Identity.Application.Common.Results.CommandErrors.Errors
{
    public class Unauthorized : CommandErrorBase
    {
        public override string Name => "Unauthorized";
        public override int Status => 401;

        public Unauthorized(string message) : base(message) { }
    }
}
