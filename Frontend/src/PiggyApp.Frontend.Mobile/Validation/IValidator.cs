namespace PiggyApp.Frontend.Mobile.Validation
{
    public interface IValidator<in T>
    {
        ValidationResult Validate(T model);
    }
}
