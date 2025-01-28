using App.Framework.Validation;

namespace App.Framework.Throw
{
    public static partial class Validators 
    {
        public static ValidationResult If<TValue>(this TValue value, Func<TValue, ValidationResult> validator) => validator(value);
        public static ValidationResult IfNull<TValue>(this TValue value, string message = null)
        {
            if (value is null)
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }
    }

    public static partial class ValidatorsAli
    {
        public static ValidationResult IfTrue(this bool value, string message = null)
        {
            if (value)
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }

        public static ValidationResult IfFalse(this bool value, string message = null)
        {
            if (!value)
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }
    }
}
