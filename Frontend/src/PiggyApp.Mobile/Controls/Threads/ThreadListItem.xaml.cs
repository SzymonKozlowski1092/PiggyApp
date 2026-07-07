using System.Windows.Input;

namespace PiggyApp.Mobile.Controls.Threads;

public partial class ThreadListItem : ContentView
{
    public static readonly BindableProperty InitialProperty = CreateProperty(nameof(Initial), string.Empty);
    public static readonly BindableProperty TitleTextProperty = CreateProperty(nameof(TitleText), string.Empty);
    public static readonly BindableProperty PrimaryMetaTextProperty = CreateProperty(nameof(PrimaryMetaText), string.Empty);
    public static readonly BindableProperty SecondaryMetaTextProperty = BindableProperty.Create(
        nameof(SecondaryMetaText),
        typeof(string),
        typeof(ThreadListItem),
        string.Empty,
        propertyChanged: OnSecondaryMetaTextChanged);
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

    public string PrimaryMetaText
    {
        get => (string)GetValue(PrimaryMetaTextProperty);
        set => SetValue(PrimaryMetaTextProperty, value);
    }

    public string SecondaryMetaText
    {
        get => (string)GetValue(SecondaryMetaTextProperty);
        set => SetValue(SecondaryMetaTextProperty, value);
    }

    public bool HasSecondaryMetaText => !string.IsNullOrWhiteSpace(SecondaryMetaText);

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

    private static void OnSecondaryMetaTextChanged(
        BindableObject bindable,
        object oldValue,
        object newValue) =>
        ((ThreadListItem)bindable).OnPropertyChanged(nameof(HasSecondaryMetaText));
}
