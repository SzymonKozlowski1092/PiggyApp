using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public class BadGateway : ApplicationErrorBase
    {
        public override string Name => "BadGateway";
        public override int Status => 502;

        public BadGateway(string message) : base(message) { }
    }
}
