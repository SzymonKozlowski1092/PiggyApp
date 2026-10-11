using System.Windows.Input;

namespace PiggyApp.Mobile.Controls.Basics;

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
        Container.ColumnDefinitions.Clear();
        _entries.Clear();

        for (int i = 0; i < Length; i++)
        {
            Container.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            int index = i;

            var entry = new FormEntry
            {
                Style = (Style)Microsoft.Maui.Controls.Application.Current!.Resources["FormInputTextStyle"],
                MaxLength = Length,
                MinimumWidthRequest = 0,
                Keyboard = Keyboard.Numeric,
                HeightRequest = 48,
                FontSize = 16,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                BackgroundColor = Colors.Transparent
            };
            SemanticProperties.SetDescription(entry, $"Cyfra {i + 1} z {Length} kodu weryfikacyjnego");
            entry.Focused += (_, _) =>
            {
                entry.CursorPosition = 0;
                entry.SelectionLength = entry.Text?.Length ?? 0;
            };

            entry.TextChanged += (s, e) =>
            {
                if (_isInternalUpdate)
                    return;

                var digits = new string((e.NewTextValue ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
                _isInternalUpdate = true;
                entry.Text = digits.Length == 0 ? string.Empty : digits[0].ToString();
                for (int offset = 1; offset < digits.Length && index + offset < _entries.Count; offset++)
                    _entries[index + offset].Text = digits[offset].ToString();
                _isInternalUpdate = false;

                if (digits.Length > 0 && index + digits.Length < _entries.Count)
                    _entries[index + digits.Length].Focus();
                else if (digits.Length > 0)
                    entry.Unfocus();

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

                HeightRequest = 48,
                MinimumWidthRequest = 0,
                Content = entry
            };
            Grid.SetColumn(border, i);
            entry.Focused += (_, _) => VisualStateManager.GoToState(border, "Focused");
            entry.Unfocused += (_, _) => VisualStateManager.GoToState(border, "Normal");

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
