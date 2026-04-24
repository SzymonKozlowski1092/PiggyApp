using PiggyApp.Frontend.Mobile.Abstractions.Common.Validators;
using System.Net.Mail;

namespace PiggyApp.Frontend.Mobile.Common.Validators
{
    public sealed class OnlyLettersValidator : IInputValidator
    {
        public string Message { get; set; } = "Pole może zawierać tylko litery";
        public bool AllowEmpty { get; set; }

        public bool Validate(string? text, out string errorMessage)
        {
            var value = text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                var isValidEmpty = AllowEmpty;
                errorMessage = isValidEmpty ? string.Empty : "To pole jest wymagane";
                return isValidEmpty;
            }

            var isValid = value.All(@char => char.IsLetter(@char));
            
            errorMessage = isValid ? string.Empty : Message;
            return isValid;
        }
    }
}
