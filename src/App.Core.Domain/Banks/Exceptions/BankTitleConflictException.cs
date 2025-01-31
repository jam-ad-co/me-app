using App.Framework.Exceptions;

namespace App.Core.Domain.Banks.Exceptions
{
    public class BankTitleConflictException : ConflictException
    {
        public BankTitleConflictException()
            : base("بانک دیگری با همین عنوان وجود دارد.")
        {
        }
    }
}
