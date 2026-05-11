using PiggyApp.Backend.Shared.Results.Application.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Results.Application.Errors
{
    public sealed class Conflict : ApplicationErrorBase
    {
        public override string Name => "Conflict";
        public override int Status => 409;

        public Conflict(string message) : base(message) { }
    }
}
