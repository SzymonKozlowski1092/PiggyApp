namespace PiggyApp.Frontend.Presentation.Abstractions.Navigation
{
    public interface IParameterReceiver<in TParameter>
    {
        Task Initialize(TParameter parameter);
    }
}
