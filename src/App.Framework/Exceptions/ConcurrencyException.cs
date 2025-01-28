namespace App.Framework.Exceptions
{
    public class ConcurrencyException : UserFriendlyException
    {
        public const string DefaultMessage = "اطلاعات توسط کاربر دیگری تغییر کرده است. دوباره تلاش کنید.";

        public ConcurrencyException()
            : base(DefaultMessage)
        {
        }

        public ConcurrencyException(string message) : base(message)
        {
        }
    }
}
