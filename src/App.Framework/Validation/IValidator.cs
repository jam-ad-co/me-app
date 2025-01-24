namespace App.Framework.Validation
{
    public interface IValidator
    {
        Task<ValidationResult> Validate<T>(T instance, CancellationToken cancellationToken = default);
    }
}
