namespace PiggyApp.Frontend.Presentation.Abstractions.Navigation
{
    public interface IShellService
    {
        Task SwitchToAuthShellAsync();
        Task SwitchToAppShellAsync();
    }
}
