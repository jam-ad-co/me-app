using App.Framework.Domain.Entities;

namespace App.Framework.Validation.Throw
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
        public static ValidationResult IfNotNull<TValue>(this TValue value, string message = null)
        {
            if (value is not null)
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }
    }

    public static partial class Validators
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

    public static partial class Validators
    {
        public static ValidationResult IfAny<T>(this IEnumerable<T> value, string message = null)
        {
            if (value.Any())
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }

        public static ValidationResult IfAny<T>(this IEnumerable<T> value, Func<T, bool> selector, string message = null)
        {
            if (value.Any(selector))
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }
    }

    public static partial class Validators
    {
        public static ValidationResult IfNotEqual<T>(this T value1, int value2, string message = null)
        {
            if (!value1.Equals(value2))
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }

        public static ValidationResult IfEqual<T>(this T value1, int value2, string message = null)
        {
            if (!value1.Equals(value2))
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }
    }

    public static partial class Validators
    {
        public static ValidationResult IfVersionNotEqual<T>(this T value, int version, string message = null)
            where T : IHaveVersion
        {
            if (value.Version != version)
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }

        public static ValidationResult IfVersionNotEqual<T>(this T value, int? version, string message = null)
            where T : IHaveVersion
        {
            if(version.HasValue
                && value.Version != version)
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }
    }

    public static partial class StringValidators
    {
        public static ValidationResult IsNullOrWhiteSpace(this string value, string message = null)
        {
            if (string.IsNullOrWhiteSpace(value))
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }

        public static ValidationResult IsNullOrEmpty(this string value, string message = null)
        {
            if (string.IsNullOrEmpty(value))
                return ValidationResult.Failure(message);

            return ValidationResult.Success();
        }
    }
}
