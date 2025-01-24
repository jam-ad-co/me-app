namespace App.Framework.Exceptions
{
    public class ConcurrencyException : UserFriendlyException
    {
        public ConcurrencyException(string message = "اطلاعات توسط کاربر دیگری تغییر کرده است. دوباره تلاش کنید.") : base(message)
        {
        }
    }
}
