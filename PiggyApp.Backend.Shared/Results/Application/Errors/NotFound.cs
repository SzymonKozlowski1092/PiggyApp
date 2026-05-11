using PiggyApp.Backend.Shared.Results.Application.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Results.Application.Errors
{
    public sealed class NotFound : ApplicationErrorBase
    {
        public override string Name => "Not found";
        public override int Status => 404;
        
        public NotFound(string message) : base(message) {}
    }
}
