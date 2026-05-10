namespace PiggyApp.Identity.Application.Common.Results.CommandErrors.Abstractions
{
    public interface ICommandError
    {
        string Name { get; }
        string Message { get; }
        int Status { get; }
    }
}
