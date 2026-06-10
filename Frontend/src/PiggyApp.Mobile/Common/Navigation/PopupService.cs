using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Mobile.Popups.Common.Dialog;

namespace PiggyApp.Mobile.Common.Navigation
{
    internal class PopupService : IPopupService
    {
        private readonly IServiceProvider _services;

        public PopupService(IServiceProvider services)
        {
            _services = services;
        }

        public async Task<TResult?> ShowAsync<TPopupViewModel, TParameter, TResult>(
            TParameter parameter)
            where TPopupViewModel : class
        {
            var popupTypeName = typeof(TPopupViewModel).Name.Replace("ViewModel", "Popup");

            var popupType = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .FirstOrDefault(t => t.Name.Equals(popupTypeName, StringComparison.Ordinal));
            if (popupType is null || !typeof(Popup).IsAssignableFrom(popupType))
            {
                throw new InvalidOperationException(
                    $"Popup view not found for view model {typeof(TPopupViewModel).FullName}");
            }

            var popup = ActivatorUtilities.CreateInstance(_services, popupType) as Popup;
            if (popup is null)
            {
                throw new InvalidOperationException("Unable to create popup instance.");
            }

            var tcs = new TaskCompletionSource<TResult?>();

            var controller = new PopupController<TResult>(popup, tcs);

            var viewModel = ActivatorUtilities.CreateInstance(
                _services,
                typeof(TPopupViewModel),
                controller);

            popup.BindingContext = viewModel;

            if (viewModel is IParameterReceiver<TParameter> receiver)
            {
                await receiver.Initialize(parameter);
            }

            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;

            if (mainPage is null)
            {
                throw new InvalidOperationException("No MainPage available to show popup.");
            }

            try
            {
                var popupClosedTask = MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await mainPage.ShowPopupAsync(popup);

                    if (!tcs.Task.IsCompleted)
                    {
                        tcs.TrySetResult(default);
                    }
                });

                var result = await tcs.Task;

                await popupClosedTask;

                return result;
            }
            catch
            { 
                try
                {
                    await popup.CloseAsync();
                }
                catch { }
                throw;
            }
        }

        public async Task<bool> ShowConfirmAsync(
            string title,
            string message,
            string accept = "OK",
            string cancel = "Anuluj")
        {
            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;

            if (mainPage is null)
            {
                return false;
            }

            var popup = new DialogConfirmPopup(title, message, accept, cancel);

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                mainPage.ShowPopup(popup);
            });

            return await popup.Result;
        }

        public async Task ShowInfoAsync(
            string title,
            string message,
            string buttonText = "OK")
        {
            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;

            if (mainPage is null)
            {
                return;
            }

            var popup = new DialogInfoPopup(title, message, buttonText);

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                mainPage.ShowPopup(popup);
            });
        }

        public async Task ShowErrorAsync(string title, string message, string buttonText = "OK")
        {
            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;

            if (mainPage is null)
            {
                return;
            }

            var popup = new DialogInfoPopup(title, message, buttonText);

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                mainPage.ShowPopup(popup);
            });
        }
    }
}
