namespace PiggyApp.Mobile.Controls;

public partial class FormTextInput : ContentView
{
    public string Title
    { 
        get => GetValue(TitleProperty) as string ?? string.Empty; 
        set => SetValue(TitleProperty, value); 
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

    public FormTextInput()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title),
        typeof(string),
        typeof(FormTextInput),
        "Title",
        propertyChanged: (bindable, oldValue, newValue) =>
        {
            var control = (FormTextInput)bindable;

            if(newValue is string stringValue && stringValue != control.TitleLabel.Text)
            {
                control.TitleLabel.Text = stringValue;
            }
        });

    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(FormTextInput),
        string.Empty,
        defaultBindingMode: BindingMode.TwoWay);

    public static readonly BindableProperty IsPasswordProperty = BindableProperty.Create(
        nameof(isPassword),
        typeof(bool),
        typeof(FormTextInput),
        false,
        propertyChanged: (bindable, oldValue, newValue) =>
        {
            var control = (FormTextInput)bindable;
            if (newValue is bool boolValue && boolValue != control.TextInput.IsPassword)
            {
                control.TextInput.IsPassword = boolValue;
            }
        });

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder),
        typeof(string),
        typeof(FormTextInput),
        "Placeholder",
        propertyChanged: (bindable, oldValue, newValue) =>
        {
            var control = (FormTextInput)bindable;

            if (newValue is string stringValue && stringValue != control.TextInput.Placeholder)
            {
                control.TextInput.Placeholder = stringValue;
            }
        });
}