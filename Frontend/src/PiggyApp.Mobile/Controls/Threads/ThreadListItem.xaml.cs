using System.Windows.Input;

namespace PiggyApp.Mobile.Controls.Threads;

public partial class ThreadListItem : ContentView
{
    public static readonly BindableProperty InitialProperty = CreateProperty(nameof(Initial), string.Empty);
    public static readonly BindableProperty TitleTextProperty = CreateProperty(nameof(TitleText), string.Empty);
    public static readonly BindableProperty TapCommandProperty = CreateProperty<ICommand?>(nameof(TapCommand));
    public static readonly BindableProperty TapCommandParameterProperty = CreateProperty<object?>(nameof(TapCommandParameter));

    public string Initial
    {
        get => (string)GetValue(InitialProperty);
        set => SetValue(InitialProperty, value);
    }

    public string TitleText
    {
        get => (string)GetValue(TitleTextProperty);
        set => SetValue(TitleTextProperty, value);
    }

    public ICommand? TapCommand
    {
        get => (ICommand?)GetValue(TapCommandProperty);
        set => SetValue(TapCommandProperty, value);
    }

    public object? TapCommandParameter
    {
        get => GetValue(TapCommandParameterProperty);
        set => SetValue(TapCommandParameterProperty, value);
    }

    public ThreadListItem()
    {
        InitializeComponent();
    }

    private static BindableProperty CreateProperty<T>(
        string name,
        T? defaultValue = default) =>
        BindableProperty.Create(
            name,
            typeof(T),
            typeof(ThreadListItem),
            defaultValue);

}
