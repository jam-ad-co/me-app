using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.Banks
{
    public static class BankExceptions
    {
        public static FieldConflictException BankTitleConflictException() 
            => FieldConflictException.Create("بانک", "عنوان");
    }
}
