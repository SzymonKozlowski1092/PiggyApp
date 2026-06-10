namespace PiggyApp.Frontend.Presentation.Validation
{
    public interface IValidator<in T>
    {
        ValidationResult Validate(T model);
    }
}
