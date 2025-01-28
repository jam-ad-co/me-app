namespace App.Framework.Validation
{
    public interface IValidator
    {
        Task<ValidationResult> ValidateAsync<T>(T instance, CancellationToken cancellationToken = default);
    }
}
