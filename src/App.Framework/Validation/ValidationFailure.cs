namespace App.Framework.Validation
{
    public class ValidationFailure
    {
        public ValidationFailure(string key, string message)
        {
            Key = key;
            Message = message;
        }

        public ValidationFailure(string message)
        {
            Key = null;
            Message = message;
        }

        public string Key { get; set; }
        public string Message { get; set; }
    }
}
