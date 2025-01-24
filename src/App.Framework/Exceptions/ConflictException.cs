namespace App.Framework.Exceptions
{
    public class ConflictException : UserFriendlyException
    {
        public ConflictException(string message) : base(message)
        {
        }
    }
}
