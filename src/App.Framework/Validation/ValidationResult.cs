namespace App.Framework.Validation
{
    public class ValidationResult
    {
        private readonly List<ValidationFailure> _errors = [];
        public bool IsValid => _errors.Count == 0;
        public IEnumerable<ValidationFailure> Errors => _errors;

        public ValidationResult()
        {
        }

        public ValidationResult(params ValidationFailure[] messages) : this()
        {
            AddErrors(messages);
        }

        public void AddError(ValidationFailure message)
        {
            _errors.Add(message);
        }

        public void AddErrors(params ValidationFailure[] messages)
        {
            _errors.AddRange(messages);
        }

        public void ClearErrors()
        {
            _errors.Clear();
        }

        public override string ToString()
        {
            return ToString(Environment.NewLine);
        }

        public string ToString(string separator)
        {
            return string.Join(separator, _errors.Select((ValidationFailure failure) => failure.Message));
        }

        public ValidationFailure FirstError() 
        {
            return _errors.FirstOrDefault();
        }


        public static ValidationResult Success() => new ValidationResult();
        public static ValidationResult Failure(params ValidationFailure[] validationFailure) => new ValidationResult(validationFailure);
        public static ValidationResult Failure(string key, string message) => new ValidationResult(new ValidationFailure(key, message));
        public static ValidationResult Failure(string message) => new ValidationResult(new ValidationFailure(message));
    }
}
