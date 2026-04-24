using System.Windows.Input;

namespace PiggyApp.Frontend.Mobile.Controls.Basics;

public partial class CodeInput : ContentView
{
    public static readonly BindableProperty LengthProperty =
        BindableProperty.Create(
            nameof(Length),
            typeof(int),
            typeof(CodeInput),
            4,
            propertyChanged: OnLengthChanged);

    public static readonly BindableProperty CodeProperty =
        BindableProperty.Create(
            nameof(Code),
            typeof(string),
            typeof(CodeInput),
            string.Empty,
            BindingMode.TwoWay,
            propertyChanged: OnCodeChanged);

    public static readonly BindableProperty CompletedCommandProperty =
        BindableProperty.Create(
            nameof(CompletedCommand),
            typeof(ICommand),
            typeof(CodeInput));

    private readonly List<Entry> _entries = new();
    private bool _isInternalUpdate;

    public event EventHandler<string>? CodeCompleted;

    public int Length
    {
        get => (int)GetValue(LengthProperty);
        set => SetValue(LengthProperty, value);
    }

    public string Code
    {
        get => (string)GetValue(CodeProperty);
        set => SetValue(CodeProperty, value);
    }

    public ICommand? CompletedCommand
    {
        get => (ICommand?)GetValue(CompletedCommandProperty);
        set => SetValue(CompletedCommandProperty, value);
    }

    public CodeInput()
    {
        InitializeComponent();
        BuildInputs();
    }

    private static void OnLengthChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        ((CodeInput)bindable).BuildInputs();
    }

    private static void OnCodeChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        var control = (CodeInput)bindable;

        if (control._isInternalUpdate)
            return;

        var code = newValue?.ToString() ?? string.Empty;

        control.SetEntriesFromCode(code);
    }

    private void BuildInputs()
    {
        Container.Children.Clear();
        _entries.Clear();

        for (int i = 0; i < Length; i++)
        {
            int index = i;

            var entry = new Entry
            {
                MaxLength = 1,
                Keyboard = Keyboard.Numeric,
                WidthRequest = 56,
                HeightRequest = 56,
                FontSize = 22,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                BackgroundColor = Colors.Transparent
            };

            entry.TextChanged += (s, e) =>
            {
                if (_isInternalUpdate)
                    return;

                if (!string.IsNullOrEmpty(e.NewTextValue))
                {
                    _isInternalUpdate = true;
                    entry.Text = e.NewTextValue[^1].ToString();
                    _isInternalUpdate = false;

                    if (index < _entries.Count - 1)
                        _entries[index + 1].Focus();
                    else
                        entry.Unfocus();
                }

                UpdateCodeFromEntries();

                if (Code.Length == Length)
                {
                    CodeCompleted?.Invoke(this, Code);

                    if (CompletedCommand?.CanExecute(Code) == true)
                        CompletedCommand.Execute(Code);
                }
            };

            var border = new Border
            {
                Style = (Style)Microsoft.Maui.Controls.Application.Current!
                    .Resources["CodeInputBorderStyle"],

                WidthRequest = 56,
                HeightRequest = 56,
                Content = entry
            };

            _entries.Add(entry);
            Container.Children.Add(border);
        }

        SetEntriesFromCode(Code);
    }

    private void UpdateCodeFromEntries()
    {
        _isInternalUpdate = true;
        Code = string.Concat(_entries.Select(x => x.Text));
        _isInternalUpdate = false;
    }

    private void SetEntriesFromCode(string code)
    {
        _isInternalUpdate = true;

        for (int i = 0; i < _entries.Count; i++)
        {
            _entries[i].Text = i < code.Length
                ? code[i].ToString()
                : string.Empty;
        }

        _isInternalUpdate = false;
    }
}