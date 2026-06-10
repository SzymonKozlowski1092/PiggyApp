using CommunityToolkit.Maui.Views;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;

namespace PiggyApp.Mobile.Common.Navigation
{
    internal class PopupController<TResult> : IPopupController<TResult>
    {
        private readonly Popup _popup;
        private readonly TaskCompletionSource<TResult?> _tcs;

        public PopupController(Popup popup, TaskCompletionSource<TResult?> tcs)
        {
            _popup = popup ?? throw new ArgumentNullException(nameof(popup));
            _tcs = tcs ?? throw new ArgumentNullException(nameof(tcs));
        }

        public async Task CloseAsync(TResult? result)
        {
            try
            {
                await _popup.CloseAsync();
            }
            finally
            {
                _tcs.TrySetResult(result);
            }
        }
    }
}