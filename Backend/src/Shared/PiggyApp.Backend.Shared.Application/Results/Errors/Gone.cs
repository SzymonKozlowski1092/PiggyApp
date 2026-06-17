using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public sealed class Gone : ApplicationErrorBase
    {
        public override string Name => "Gone";
        public override int Status => 410;

        public Gone(string message) : base(message) { }
    }
}
