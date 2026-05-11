namespace PiggyApp.Backend.Shared.Results.Application.Errors.Abstractions
{
    public interface IApplicationError
    {
        string Name { get; }
        string Message { get; }
        int Status { get; }
    }
}
