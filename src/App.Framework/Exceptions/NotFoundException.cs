namespace App.Framework.Exceptions
{
    public class NotFoundException : UserFriendlyException
    {
        public const string DefaultMessage = "اطلاعات مورد نظر شما وجود ندارد یا ممکن است حذف شده باشد.";
        public NotFoundException() 
            : base(DefaultMessage)
        {
        }

        public NotFoundException(string message) 
            : base(message)
        {
        }
    }
}
