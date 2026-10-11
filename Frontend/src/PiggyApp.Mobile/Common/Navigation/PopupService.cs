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

            var tcs = new TaskCompletionSource<TResult?>(TaskCreationOptions.RunContinuationsAsynchronously);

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
                    var options = new CommunityToolkit.Maui.PopupOptions
                    {
                        // Do not dismiss a write form while its API request is in flight.
                        CanBeDismissedByTappingOutsideOfPopup = popup is not Popups.Threads.ThreadEditorPopup
                    };
                    await mainPage.ShowPopupAsync(popup, options);

                    if (!tcs.Task.IsCompleted)
                    {
                        tcs.TrySetResult(default);
                    }
                });

                // A presentation failure must not leave the caller waiting forever for a choice.
                await Task.WhenAny(tcs.Task, popupClosedTask);
                if (popupClosedTask.IsFaulted || popupClosedTask.IsCanceled)
                    await popupClosedTask;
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

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await mainPage.ShowPopupAsync(popup);
            });

            // Dismissing outside the card/back is cancellation, not an unresolved command.
            return popup.Result.IsCompletedSuccessfully && await popup.Result;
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

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await mainPage.ShowPopupAsync(popup);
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

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await mainPage.ShowPopupAsync(popup);
            });
        }
    }
}
