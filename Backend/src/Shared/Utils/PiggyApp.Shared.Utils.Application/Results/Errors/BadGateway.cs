using PiggyApp.Shared.Utils.Application.Results.Errors.Abstractions;

namespace PiggyApp.Shared.Utils.Application.Results.Errors
{
    public class BadGateway(string message) : ApplicationErrorBase(message)
    {
        public override string Name => "BadGateway";
        public override int Status => 502;
    }
}
