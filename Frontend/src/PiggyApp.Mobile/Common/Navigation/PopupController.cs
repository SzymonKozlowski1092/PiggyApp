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
            // Publish the choice before ShowPopupAsync completes; otherwise its dismissal
            // fallback can replace this value with default. PopupService still waits for
            // the actual close before returning to navigation or opening another popup.
            _tcs.TrySetResult(result);
            await _popup.CloseAsync();
        }
    }
}
