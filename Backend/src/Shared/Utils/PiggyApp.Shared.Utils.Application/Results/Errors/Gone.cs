using PiggyApp.Shared.Utils.Application.Results.Errors.Abstractions;

namespace PiggyApp.Shared.Utils.Application.Results.Errors
{
    public sealed class Gone(string message) : ApplicationErrorBase(message)
    {
        public override string Name => "Gone";
        public override int Status => 410;
    }
}
