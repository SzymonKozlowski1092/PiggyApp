namespace PiggyApp.Shared.Utils.Domain.Results.Errors
{
    public sealed record DomainError(
        string Code,
        string Message,
        DomainErrorType Type = DomainErrorType.BusinessRule);
}
