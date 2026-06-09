namespace PiggyApp.Frontend.Presentation.Abstractions.Navigation
{
    public interface IPopupController<TResult>
    {
        Task CloseAsync(TResult? result);
    }
}
