using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Results.Errors
{
    public sealed class NotFound : ApplicationErrorBase
    {
        public override string Name => "Not found";
        public override int Status => 404;
        
        public NotFound(string message) : base(message) {}
    }
}
