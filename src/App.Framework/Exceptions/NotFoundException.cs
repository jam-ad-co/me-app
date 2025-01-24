namespace App.Framework.Exceptions
{
    public class NotFoundException : UserFriendlyException
    {
        public NotFoundException(string message = "اطلاعات مورد نظر شما وجود ندارد یا ممکن است حذف شده باشد.") : base(message)
        {
        }
    }
}
