using PiggyApp.Backend.Shared.Results.Application.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Results.Application.Errors
{
    public class Forbidden : ApplicationErrorBase
    {
        public override string Name => "Forbidden";
        public override int Status => 403;

        public Forbidden(string message) : base(message) { }
    }
}
