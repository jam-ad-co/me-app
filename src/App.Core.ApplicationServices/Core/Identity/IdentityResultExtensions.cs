using App.Framework.Exceptions;
using App.Framework.Validation;
using Microsoft.AspNetCore.Identity;

namespace App.Core.ApplicationServices.Core.Identity
{
    public static class IdentityResultExtensions
    {
        public static ValidationResult ToValidationResult(this IdentityResult result) 
        {
            if (result == null || result.Succeeded)
                return new();
            else
                return new(result.Errors.Select(x => new ValidationFailure(x.Code, x.Description)).ToArray());
        }

        public static void ThrowIfFailed(this IdentityResult result, string message = "")
        {
            if (result == null || result.Succeeded)
                return;

            if (string.IsNullOrEmpty(message))
                throw new BadRequestException(result.ToValidationResult());
            else
                throw new BadRequestException(message, result.ToValidationResult());
        }
    }
}
