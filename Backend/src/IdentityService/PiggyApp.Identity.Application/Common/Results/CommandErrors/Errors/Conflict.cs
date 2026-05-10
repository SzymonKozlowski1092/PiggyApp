using PiggyApp.Identity.Application.Common.Results.CommandErrors.Abstractions;

namespace PiggyApp.Identity.Application.Common.Results.CommandErrors.Errors
{
    public sealed class Conflict : CommandErrorBase
    {
        public override string Name => "Conflict";
        public override int Status => 409;

        public Conflict(string message) : base(message) { }
    }
}
