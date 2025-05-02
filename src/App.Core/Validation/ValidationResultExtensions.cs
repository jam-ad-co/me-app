using App.Core.Domain.Exceptions;
using App.Framework.Validation;

namespace App.Core.Validation
{
    public static class ValidationResultExtensions
    {
        public static void ThrowBusinessException(this ValidationResult validationResult, string message)
        {
            throw BusinessException.Create(message);
        }
    }
}
