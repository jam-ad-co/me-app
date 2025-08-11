using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.CashDesks
{
    public static class CashDeskExceptions 
    {
        public static FieldConflictException CashBoxCodeConflictException() 
            => FieldConflictException.Create("صندوق", "کد");

        public static FieldConflictException CashBoxTitleConflictException() 
            => FieldConflictException.Create("صندوق", "عنوان");
    }
}
