using App.Framework.Exceptions;

namespace App.Framework.Validation
{
    public class ValidationException : UserFriendlyException 
    {
        public ValidationResult ValidationResult { get; private set; }

        public ValidationException(ValidationResult validationResult)
            : base(validationResult.FirstError().Message)
        {
            ValidationResult = validationResult;
        }
    }
}
