using App.Framework.Exceptions;

namespace App.Core.Domain.Banks.Exceptions
{
    public class BankTitleConlictException : ConflictException
    {
        public BankTitleConlictException()
            : base("بانک دیگری با همین عنوان وجود دارد.")
        {
        }

        public static BankTitleConlictException Create() => new BankTitleConlictException();
    }
}
