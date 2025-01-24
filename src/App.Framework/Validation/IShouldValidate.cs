namespace App.Framework.Validation
{
    public interface IShouldValidate
    {
        ValidationResult Validate(CancellationToken cancellationToken = default);
    }
}
