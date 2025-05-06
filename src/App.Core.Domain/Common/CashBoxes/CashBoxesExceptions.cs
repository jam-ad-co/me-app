using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.CashBoxes
{
    public static class CashBoxesExceptions
    {
        public static FieldConflictException CashBoxCodeConflictException() =>
            FieldConflictException.Create("صندوق", "کد");

        public static FieldConflictException CashBoxTitleConflictException() =>
            FieldConflictException.Create("صندوق", "عنوان");
    }
}
