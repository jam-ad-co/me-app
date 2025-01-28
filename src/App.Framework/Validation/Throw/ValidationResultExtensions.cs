namespace App.Framework.Validation.Throw
{

    public static partial class ValidationResultExtensions
    {
        public static void Throw<TException>(this ValidationResult validationResult, Func<ValidationResult, TException> exceptionFactory)
            where TException : Exception
        {
            if (!validationResult.IsValid)
                throw exceptionFactory(validationResult);
        }

        public static void Throw<TException>(this ValidationResult validationResult)
            where TException : Exception, new()
        {
            if (!validationResult.IsValid)
                throw new TException();
        }
    }
}
