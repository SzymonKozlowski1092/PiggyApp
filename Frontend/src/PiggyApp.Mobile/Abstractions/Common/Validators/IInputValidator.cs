namespace PiggyApp.Mobile.Abstractions.Common.Validators
{
    public interface IInputValidator
    {
        bool Validate(string? text, out string errorMessage);
    }
}
