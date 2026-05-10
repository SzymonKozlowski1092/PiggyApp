using PiggyApp.Identity.Application.Common.Results.CommandErrors.Abstractions;

namespace PiggyApp.Identity.Application.Common.Results.CommandErrors.Errors
{
    public class Forbidden : CommandErrorBase
    {
        public override string Name => "Forbidden";
        public override int Status => 403;

        public Forbidden(string message) : base(message) { }
    }
}
