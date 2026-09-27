namespace PiggyApp.Mobile.Controls.Basics;

// Marks inputs whose surrounding MAUI Border supplies their normal/error/focus outline.
// Other native Entry controls retain the platform's default focus treatment.
public sealed class FormEntry : Entry
{
    public FormEntry()
    {
        // The surrounding border replaces native input chrome on Windows.
        // Composite inputs (ValidatedInput / CodeInput) keep their own validation states.
        Focused += (_, _) => UpdateContainerFocus("Focused");
        Unfocused += (_, _) => UpdateContainerFocus("Normal");
    }

    private void UpdateContainerFocus(string state)
    {
        if (Parent is Border border)
            VisualStateManager.GoToState(border, state);
    }
}
