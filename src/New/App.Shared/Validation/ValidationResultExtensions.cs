using App.Shared.Domain.Exceptions;
using App.Framework.Validation;

namespace App.Shared.Validation
{
    public static class ValidationResultExtensions
    {
        public static void ThrowBusinessException(this ValidationResult validationResult, string message)
        {
            throw BusinessException.Create(message);
        }
    }
}
