using PiggyApp.Frontend.Core.Constants.Threads;
using PiggyApp.Frontend.Presentation.ViewModels.Threads;
using PiggyApp.Mobile.Controls.Navigation;

namespace PiggyApp.Mobile.Views.Threads;

public partial class ThreadsListPage : ContentPage, IQueryAttributable
{
    private const string ThreadTypeQueryKey = "threadType";
    private const string NewThreadButtonAnimationName = "NewThreadButtonSlide";
    private const double NewThreadButtonHiddenTranslation = 88;
    private const double ScrollDeltaThreshold = 2;
    private const uint NewThreadButtonHideAnimationLength = 420;
    private const uint NewThreadButtonShowAnimationLength = 220;

    private readonly ThreadsListViewModel _viewModel;
    private ThreadTypeFilter _threadType = ThreadTypeFilter.Group;
    private bool _isNewThreadButtonVisible = true;
    private bool _isVisible;

    public ThreadsListPage(ThreadsListViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var threadType = query.TryGetValue(ThreadTypeQueryKey, out var value)
            ? ParseThreadType(value)
            : _threadType;

        var hasChanged = _threadType != threadType;
        _threadType = threadType;
        // Shell applies query arguments before first appearance, and reapplies them
        // on return. Only an in-place tab change needs a separate load here.
        if (_isVisible && hasChanged) _ = ConfigureAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _isVisible = true;
        SetNewThreadButtonVisibility(isVisible: true);
        await ConfigureAsync();
    }

    protected override void OnDisappearing()
    {
        _isVisible = false;
        base.OnDisappearing();
    }

    private async Task ConfigureAsync()
    {
        BottomNavigation.SelectedItem = _threadType == ThreadTypeFilter.Group
            ? NavigationItemPosition.Left
            : NavigationItemPosition.Right;

        await _viewModel.ConfigureAsync(_threadType);
    }

    private void OnThreadsScrolled(object? sender, ItemsViewScrolledEventArgs e)
    {
        if (e.VerticalOffset <= 0)
        {
            SetNewThreadButtonVisibility(isVisible: true);
            return;
        }

        if (Math.Abs(e.VerticalDelta) < ScrollDeltaThreshold)
        {
            return;
        }

        SetNewThreadButtonVisibility(isVisible: e.VerticalDelta < 0);
    }

    private void SetNewThreadButtonVisibility(bool isVisible)
    {
        if (_isNewThreadButtonVisible == isVisible)
        {
            return;
        }

        _isNewThreadButtonVisible = isVisible;
        NewThreadButton.AbortAnimation(NewThreadButtonAnimationName);

        var targetTranslation = isVisible
            ? 0
            : NewThreadButtonHiddenTranslation;
        var animation = new Animation(
            callback: value => NewThreadButton.TranslationY = value,
            start: NewThreadButton.TranslationY,
            end: targetTranslation,
            easing: Easing.CubicInOut);

        animation.Commit(
            NewThreadButton,
            NewThreadButtonAnimationName,
            length: isVisible
                ? NewThreadButtonShowAnimationLength
                : NewThreadButtonHideAnimationLength);
    }

    private static ThreadTypeFilter ParseThreadType(object value)
    {
        if (value is ThreadTypeFilter threadType && IsSupportedThreadType(threadType))
        {
            return threadType;
        }

        return Enum.TryParse<ThreadTypeFilter>(
            Uri.UnescapeDataString(value.ToString() ?? string.Empty),
            ignoreCase: true,
            out var parsedType) && IsSupportedThreadType(parsedType)
            ? parsedType
            : ThreadTypeFilter.Group;
    }

    private static bool IsSupportedThreadType(ThreadTypeFilter threadType)
        => threadType is ThreadTypeFilter.Group or ThreadTypeFilter.Contact;
}
