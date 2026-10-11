using System.Windows.Input;

namespace PiggyApp.Mobile.Controls.Threads;

public partial class ThreadListItem : ContentView
{
    public static readonly BindableProperty InitialProperty = CreateProperty(nameof(Initial), string.Empty);
    public static readonly BindableProperty TitleTextProperty = CreateProperty(nameof(TitleText), string.Empty);
    public static readonly BindableProperty SubtitleProperty = CreateProperty(nameof(Subtitle), string.Empty);
    public static readonly BindableProperty BalanceTextProperty = CreateProperty(nameof(BalanceText), string.Empty);
    public static readonly BindableProperty ImageSourceProperty = CreateProperty(nameof(ImageSource), "figma_thread.png");
    public static readonly BindableProperty BalanceColorProperty = CreateProperty(nameof(BalanceColor), Color.FromArgb("#0084FF"));
    public static readonly BindableProperty IsContactProperty = CreateProperty(nameof(IsContact), false);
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

    public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string BalanceText { get => (string)GetValue(BalanceTextProperty); set => SetValue(BalanceTextProperty, value); }
    public string ImageSource { get => (string)GetValue(ImageSourceProperty); set => SetValue(ImageSourceProperty, value); }
    public Color BalanceColor { get => (Color)GetValue(BalanceColorProperty); set => SetValue(BalanceColorProperty, value); }
    public bool IsContact { get => (bool)GetValue(IsContactProperty); set => SetValue(IsContactProperty, value); }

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
