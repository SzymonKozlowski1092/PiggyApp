using PiggyApp.Frontend.Mobile.Abstractions.Common.Validators;
using PiggyApp.Frontend.Mobile.Controls.Basics;

namespace PiggyApp.Frontend.Mobile.Controls;

public partial class LabeledTextInput : ContentView
{
    public string Title
    { 
        get => GetValue(TitleProperty) as string ?? string.Empty; 
        set => SetValue(TitleProperty, value); 
    }

    public IInputValidator? Validator
    {
        get => GetValue(ValidatorProperty) as IInputValidator;
        set => SetValue(ValidatorProperty, value);
    }

    public string Text
    {
        get => GetValue(TextProperty) as string ?? string.Empty;
        set => SetValue(TextProperty, value);
    }

    public bool? isPassword
    {
        get => GetValue(IsPasswordProperty) as bool? ?? false;
        set => SetValue(IsPasswordProperty, value);
    }

    public string Placeholder
    {
        get => GetValue(PlaceholderProperty) as string ?? string.Empty;
        set => SetValue(PlaceholderProperty, value);
    }

    public LabeledTextInput()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title),
        typeof(string),
        typeof(LabeledTextInput),
        "Title",
        propertyChanged: (bindable, oldValue, newValue) =>
        {
            var control = (LabeledTextInput)bindable;

            if(newValue is string stringValue && stringValue != control.TitleLabel.Text)
            {
                control.TitleLabel.Text = stringValue;
            }
        });

    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(LabeledTextInput),
        string.Empty,
        defaultBindingMode: BindingMode.TwoWay);

    public static readonly BindableProperty IsPasswordProperty = BindableProperty.Create(
        nameof(isPassword),
        typeof(bool),
        typeof(LabeledTextInput),
        false,
        propertyChanged: (bindable, oldValue, newValue) =>
        {
            var control = (LabeledTextInput)bindable;
            if (newValue is bool boolValue && boolValue != control.Input.IsPassword)
            {
                control.Input.IsPassword = boolValue;
            }
        });

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder),
        typeof(string),
        typeof(LabeledTextInput),
        "Placeholder",
        propertyChanged: (bindable, oldValue, newValue) =>
        {
            var control = (LabeledTextInput)bindable;

            if (newValue is string stringValue && stringValue != control.Input.Placeholder)
            {
                control.Input.Placeholder = stringValue;
            }
        });

    public static readonly BindableProperty ValidatorProperty = BindableProperty.Create(
        nameof(Validator),
        typeof(IInputValidator),
        typeof(LabeledTextInput),
        null);
}