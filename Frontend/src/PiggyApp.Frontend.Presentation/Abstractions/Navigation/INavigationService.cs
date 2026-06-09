namespace PiggyApp.Frontend.Presentation.Abstractions.Navigation
{
    public interface INavigationService
    {
        Task GoToAsync<TViewModel>()
        where TViewModel : class;

        Task GoToAsync<TViewModel, TParameter>(TParameter parameter)
            where TViewModel : class;

        Task GoToAndClearStackAsync<TViewModel>()
            where TViewModel : class;

        Task GoBackAsync();
    }
}
