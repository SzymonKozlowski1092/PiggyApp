using PiggyApp.Frontend.Mobile.Abstractions.Common.Validators;

namespace PiggyApp.Frontend.Mobile.Common.Validators
{
    public sealed class RequiredValidator : IInputValidator
    {
        public string Message { get; set; } = "Pole jest wymagane";

        public bool Validate(string? text, out string errorMessage)
        {
            var isValid = !string.IsNullOrWhiteSpace(text);
            errorMessage = isValid ? string.Empty : Message;
            return isValid;
        }
    }
}
