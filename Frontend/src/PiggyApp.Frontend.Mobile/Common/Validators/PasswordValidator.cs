using PiggyApp.Frontend.Mobile.Abstractions.Common.Validators;
using System.Linq;

namespace PiggyApp.Frontend.Mobile.Common.Validators
{
    public class PasswordValidator : IInputValidator
    {
        public string Message { get; set; } =
            "Hasło musi mieć co najmniej 8 znaków, jedną cyfrę i jedną dużą literę";

        public bool AllowEmpty { get; set; }

        public bool Validate(string? text, out string errorMessage)
        {
            var value = text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                var isValidEmpty = AllowEmpty;

                errorMessage = isValidEmpty
                    ? string.Empty
                    : "Hasło jest wymagane";

                return isValidEmpty;
            }

            bool hasMinLength = value.Length >= 8;
            bool hasDigit = value.Any(char.IsDigit);
            bool hasUppercase = value.Any(char.IsUpper);

            bool isValid = hasMinLength && hasDigit && hasUppercase;

            errorMessage = isValid
                ? string.Empty
                : Message;

            return isValid;
        }
    }
}