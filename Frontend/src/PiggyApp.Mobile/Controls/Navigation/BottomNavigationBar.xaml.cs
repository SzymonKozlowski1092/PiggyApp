using System.Windows.Input;

namespace PiggyApp.Mobile.Controls.Navigation;

public enum NavigationItemPosition
{
    Left,
    Center,
    Right
}

public partial class BottomNavigationBar : ContentView
{
    private static readonly Color DefaultPrimaryColor = Color.FromArgb("#0084FF");
    private static readonly Color DefaultSecondaryColor = Color.FromArgb("#949494");

    public static readonly BindableProperty LeftIconProperty = CreateProperty<ImageSource?>(nameof(LeftIcon));
    public static readonly BindableProperty CenterIconProperty = CreateProperty<ImageSource?>(nameof(CenterIcon));
    public static readonly BindableProperty RightIconProperty = CreateProperty<ImageSource?>(nameof(RightIcon));

    public static readonly BindableProperty LeftLabelProperty = CreateProperty(nameof(LeftLabel), string.Empty);
    public static readonly BindableProperty CenterLabelProperty = CreateProperty(nameof(CenterLabel), string.Empty);
    public static readonly BindableProperty RightLabelProperty = CreateProperty(nameof(RightLabel), string.Empty);

    public static readonly BindableProperty LeftRouteProperty = CreateProperty(nameof(LeftRoute), string.Empty);
    public static readonly BindableProperty CenterRouteProperty = CreateProperty(nameof(CenterRoute), string.Empty);
    public static readonly BindableProperty RightRouteProperty = CreateProperty(nameof(RightRoute), string.Empty);

    public static readonly BindableProperty LeftCommandProperty = CreateProperty<ICommand?>(nameof(LeftCommand));
    public static readonly BindableProperty CenterCommandProperty = CreateProperty<ICommand?>(nameof(CenterCommand));
    public static readonly BindableProperty RightCommandProperty = CreateProperty<ICommand?>(nameof(RightCommand));

    public static readonly BindableProperty SelectedItemProperty = CreateProperty(
        nameof(SelectedItem),
        NavigationItemPosition.Center,
        OnAppearancePropertyChanged);

    public static readonly BindableProperty PrimaryColorProperty = CreateProperty(
        nameof(PrimaryColor),
        DefaultPrimaryColor,
        OnAppearancePropertyChanged);

    public static readonly BindableProperty SecondaryColorProperty = CreateProperty(
        nameof(SecondaryColor),
        DefaultSecondaryColor,
        OnAppearancePropertyChanged);

    public ImageSource? LeftIcon
    {
        get => (ImageSource?)GetValue(LeftIconProperty);
        set => SetValue(LeftIconProperty, value);
    }

    public ImageSource? CenterIcon
    {
        get => (ImageSource?)GetValue(CenterIconProperty);
        set => SetValue(CenterIconProperty, value);
    }

    public ImageSource? RightIcon
    {
        get => (ImageSource?)GetValue(RightIconProperty);
        set => SetValue(RightIconProperty, value);
    }

    public string LeftLabel
    {
        get => (string)GetValue(LeftLabelProperty);
        set => SetValue(LeftLabelProperty, value);
    }

    public string CenterLabel
    {
        get => (string)GetValue(CenterLabelProperty);
        set => SetValue(CenterLabelProperty, value);
    }

    public string RightLabel
    {
        get => (string)GetValue(RightLabelProperty);
        set => SetValue(RightLabelProperty, value);
    }

    public string LeftRoute
    {
        get => (string)GetValue(LeftRouteProperty);
        set => SetValue(LeftRouteProperty, value);
    }

    public string CenterRoute
    {
        get => (string)GetValue(CenterRouteProperty);
        set => SetValue(CenterRouteProperty, value);
    }

    public string RightRoute
    {
        get => (string)GetValue(RightRouteProperty);
        set => SetValue(RightRouteProperty, value);
    }

    public ICommand? LeftCommand
    {
        get => (ICommand?)GetValue(LeftCommandProperty);
        set => SetValue(LeftCommandProperty, value);
    }

    public ICommand? CenterCommand
    {
        get => (ICommand?)GetValue(CenterCommandProperty);
        set => SetValue(CenterCommandProperty, value);
    }

    public ICommand? RightCommand
    {
        get => (ICommand?)GetValue(RightCommandProperty);
        set => SetValue(RightCommandProperty, value);
    }

    public NavigationItemPosition SelectedItem
    {
        get => (NavigationItemPosition)GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public Color PrimaryColor
    {
        get => (Color)GetValue(PrimaryColorProperty);
        set => SetValue(PrimaryColorProperty, value);
    }

    public Color SecondaryColor
    {
        get => (Color)GetValue(SecondaryColorProperty);
        set => SetValue(SecondaryColorProperty, value);
    }

    public Color LeftItemColor =>
        SelectedItem == NavigationItemPosition.Left ? PrimaryColor : SecondaryColor;

    public Color CenterItemColor =>
        SelectedItem == NavigationItemPosition.Center ? PrimaryColor : SecondaryColor;

    public Color CenterLabelColor =>
        SelectedItem == NavigationItemPosition.Center ? PrimaryColor : SecondaryColor;

    public Color RightItemColor =>
        SelectedItem == NavigationItemPosition.Right ? PrimaryColor : SecondaryColor;

    public BottomNavigationBar()
    {
        InitializeComponent();
        UpdateSelection();
    }

    private async void OnLeftTapped(object? sender, TappedEventArgs e) =>
        await ExecuteOrNavigateAsync(LeftCommand, LeftRoute);

    private async void OnCenterTapped(object? sender, TappedEventArgs e) =>
        await ExecuteOrNavigateAsync(CenterCommand, CenterRoute);

    private async void OnRightTapped(object? sender, TappedEventArgs e) =>
        await ExecuteOrNavigateAsync(RightCommand, RightRoute);

    private static async Task ExecuteOrNavigateAsync(ICommand? command, string route)
    {
        if (command?.CanExecute(null) is true)
        {
            command.Execute(null);
            return;
        }

        if (Shell.Current is null || string.IsNullOrWhiteSpace(route))
            return;

        var currentRoute = Shell.Current.CurrentState.Location.OriginalString.TrimStart('/');
        if (currentRoute.Equals(route.TrimStart('/'), StringComparison.OrdinalIgnoreCase))
            return;

        await Shell.Current.GoToAsync(route);
    }

    private static BindableProperty CreateProperty<T>(
        string name,
        T? defaultValue = default,
        BindableProperty.BindingPropertyChangedDelegate? propertyChanged = null) =>
        BindableProperty.Create(
            name,
            typeof(T),
            typeof(BottomNavigationBar),
            defaultValue,
            propertyChanged: propertyChanged);

    private static void OnAppearancePropertyChanged(
        BindableObject bindable,
        object oldValue,
        object newValue) =>
        ((BottomNavigationBar)bindable).UpdateSelection();

    private void UpdateSelection()
    {
        OnPropertyChanged(nameof(LeftItemColor));
        OnPropertyChanged(nameof(CenterItemColor));
        OnPropertyChanged(nameof(CenterLabelColor));
        OnPropertyChanged(nameof(RightItemColor));
    }
}
