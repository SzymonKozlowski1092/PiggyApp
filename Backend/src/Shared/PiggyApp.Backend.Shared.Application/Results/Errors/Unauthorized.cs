using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public class Unauthorized : ApplicationErrorBase
    {
        public override string Name => "Unauthorized";
        public override int Status => 401;

        public Unauthorized(string message) : base(message) { }
    }
}
