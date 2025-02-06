using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Banks.Exceptions
{
    public class BankTitleConflictException : FieldConflictExceptions
    {
        public BankTitleConflictException()
            : base("بانک", "عنوان")
        {
        }
    }
}
