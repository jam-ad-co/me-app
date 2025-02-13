namespace App.Framework.Exceptions
{
    public class UserFriendlyException : Exception
    {
        public UserFriendlyException()
        {
        }

        public UserFriendlyException(string message) : base(message)
        {
        }

        public UserFriendlyException(string message, Exception innerException) : base(message, innerException)
        {
        }

        public int StatusCode { get; set; }
        public string ErrorCode { get; set; }
    }
}
