namespace PiggyApp.Backend.Shared.Results.Domain.Errors
{
    public enum DomainErrorType
    {
        Validation,
        BusinessRule,
        NotFound,
        Conflict,
        UnprocessableEntity,
        Forbidden
    }
}
