using PiggyApp.Frontend.Mobile.Abstractions.Common.Validators;

namespace PiggyApp.Frontend.Mobile.Common.Validators
{
    public class CompareTextValidator : BindableObject, IInputValidator
    {
        public static readonly BindableProperty CompareToProperty =
            BindableProperty.Create(
                nameof(CompareTo),
                typeof(string),
                typeof(CompareTextValidator),
                string.Empty);

        public string CompareTo
        {
            get => (string)GetValue(CompareToProperty);
            set => SetValue(CompareToProperty, value);
        }

        public string Message { get; set; } = "Hasła nie są takie same";
        public bool AllowEmpty { get; set; }

        public bool Validate(string? text, out string errorMessage)
        {
            var value = text?.Trim() ?? string.Empty;
            var compareValue = CompareTo?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                var isValidEmpty = AllowEmpty;
                errorMessage = isValidEmpty ? string.Empty : "Powtórzenie hasła jest wymagane";
                return isValidEmpty;
            }

            var isValid = value == compareValue;
            errorMessage = isValid ? string.Empty : Message;
            return isValid;
        }
    }
}