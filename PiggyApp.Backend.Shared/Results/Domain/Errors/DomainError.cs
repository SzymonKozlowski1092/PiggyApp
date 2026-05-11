namespace PiggyApp.Backend.Shared.Results.Domain.Errors
{
    public sealed record DomainError(
        string Code,
        string Message,
        DomainErrorType Type = DomainErrorType.BusinessRule);
}
