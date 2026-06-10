using PiggyApp.Frontend.Presentation.Common;

namespace PiggyApp.Frontend.Presentation.Abstractions.Navigation
{
    public interface IPopupService
    {
        Task<TResult?> ShowAsync<TPopupViewModel, TParameter, TResult>(
        TParameter parameter)
        where TPopupViewModel : class;

        async Task ShowAsync<TPopupViewModel>()
            where TPopupViewModel : class
        {
            await ShowAsync<TPopupViewModel, Nothing, Nothing>(Nothing.Value);
        }

        Task ShowInfoAsync(string title, string message, string buttonText = "OK");

        Task ShowErrorAsync(string title, string message, string buttonText = "OK");

        Task<bool> ShowConfirmAsync(
            string title,
            string message,
            string accept = "OK",
            string cancel = "Anuluj");
    }
}
