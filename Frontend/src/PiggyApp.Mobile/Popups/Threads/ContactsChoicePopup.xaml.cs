using CommunityToolkit.Maui.Views;

namespace PiggyApp.Mobile.Popups.Threads;

public partial class ContactsChoicePopup : Popup
{
    private Window? _window;

    public ContactsChoicePopup()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        _window = Window;
        if (_window is not null) _window.SizeChanged += OnWindowSizeChanged;
        UpdateSize();
    }

    private void OnUnloaded(object? sender, EventArgs e)
    {
        if (_window is not null) _window.SizeChanged -= OnWindowSizeChanged;
        _window = null;
    }

    private void OnWindowSizeChanged(object? sender, EventArgs e) => UpdateSize();

    private void UpdateSize()
    {
        // Let the popup host constrain its content after applying margins and its border.
        MaximumWidthRequest = 480;
        if (_window?.Height > 0) MaximumHeightRequest = Math.Max(1, _window.Height - 64);
    }
}
