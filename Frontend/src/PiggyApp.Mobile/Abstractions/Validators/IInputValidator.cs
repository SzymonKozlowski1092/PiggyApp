namespace PiggyApp.Mobile.Abstractions.Validators
{
    public interface IInputValidator
    {
        bool Validate(string? text, out string errorMessage);
    }
}
