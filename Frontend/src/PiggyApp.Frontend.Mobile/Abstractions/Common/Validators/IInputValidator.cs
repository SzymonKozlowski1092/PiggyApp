namespace PiggyApp.Frontend.Mobile.Abstractions.Common.Validators
{
    public interface IInputValidator
    {
        bool Validate(string? text, out string errorMessage);
    }
}
