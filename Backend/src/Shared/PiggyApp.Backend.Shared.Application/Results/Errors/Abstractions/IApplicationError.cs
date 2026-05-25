namespace PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions
{
    public interface IApplicationError
    {
        string Name { get; }
        string Message { get; }
        int Status { get; }
    }
}
