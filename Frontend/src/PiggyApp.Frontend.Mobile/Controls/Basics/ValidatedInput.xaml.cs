using PiggyApp.Frontend.Mobile.Abstractions.Common.Validators;
using System.ComponentModel;

namespace PiggyApp.Frontend.Mobile.Controls.Basics;

public partial class ValidatedInput : ContentView
{
    public string Text
    {
        get => GetValue(TextProperty) as string ?? string.Empty;
        set => SetValue(TextProperty, value);
    }

    public string Placeholder
    {
        get => GetValue(PlaceholderProperty) as string ?? string.Empty;
        set => SetValue(PlaceholderProperty, value);
    }

    public bool IsPassword
    {
        get => (bool)GetValue(IsPasswordProperty);
        set => SetValue(IsPasswordProperty, value);
    }

    public bool HasError
    {
        get => (bool)GetValue(HasErrorProperty);
        set => SetValue(HasErrorProperty, value);
    }

    public string ErrorText
    {
        get => GetValue(ErrorTextProperty) as string ?? string.Empty;
        set => SetValue(ErrorTextProperty, value);
    }

    public IInputValidator? Validator
    {
        get => GetValue(ValidatorProperty) as IInputValidator;
        set => SetValue(ValidatorProperty, value);
    }

    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(ValidatedInput),
        string.Empty,
        BindingMode.TwoWay);

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder),
        typeof(string),
        typeof(ValidatedInput),
        string.Empty);

    public static readonly BindableProperty IsPasswordProperty = BindableProperty.Create(
        nameof(IsPassword),
        typeof(bool),
        typeof(ValidatedInput),
        false);

    public static readonly BindableProperty HasErrorProperty = BindableProperty.Create(
        nameof(HasError),
        typeof(bool),
        typeof(ValidatedInput),
        false,
        propertyChanged: OnValidationStateChanged);

    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(ValidatedInput),
        string.Empty);

    public static readonly BindableProperty ValidatorProperty = BindableProperty.Create(
        nameof(Validator),
        typeof(IInputValidator),
        typeof(ValidatedInput),
        null,
        propertyChanged: OnValidatorChanged);

    public ValidatedInput()
    {
        InitializeComponent();
        Input.TextChanged += Input_TextChanged;
        UpdateVisualState();
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();

        if (Validator is BindableObject bindableValidator)
            bindableValidator.BindingContext = BindingContext;
    }

    private void Input_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (Text != e.NewTextValue)
            Text = e.NewTextValue ?? string.Empty;

        Validate();
    }

    private static void OnValidationStateChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((ValidatedInput)bindable).UpdateVisualState();
    }

    private static void OnValidatorChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var control = (ValidatedInput)bindable;

        if (oldValue is INotifyPropertyChanged oldNotify)
            oldNotify.PropertyChanged -= control.Validator_PropertyChanged;

        if (newValue is INotifyPropertyChanged newNotify)
            newNotify.PropertyChanged += control.Validator_PropertyChanged;

        if (newValue is BindableObject bindableValidator)
            bindableValidator.BindingContext = control.BindingContext;

        control.Validate();
    }

    private void Validator_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        Validate();
    }

    public bool Validate()
    {
        if (Validator is null)
        {
            HasError = false;
            ErrorText = string.Empty;
            return true;
        }

        var isValid = Validator.Validate(Text, out var error);
        HasError = !isValid;
        ErrorText = error;
        UpdateVisualState();
        return isValid;
    }

    private void UpdateVisualState()
    {
        if (HasError)
            InputBorderStyle.Stroke = Colors.Red;
        else
            InputBorderStyle.ClearValue(Border.StrokeProperty);
    }
}