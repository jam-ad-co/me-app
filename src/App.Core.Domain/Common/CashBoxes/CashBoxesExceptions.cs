using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.CashBoxes
{
    public static class CashBoxesExceptions
    {
        public static FieldConflictExceptions CashBoxCodeConflictException() =>
            FieldConflictExceptions.Create("صندوق", "کد");

        public static FieldConflictExceptions CashBoxTitleConflictException() =>
            FieldConflictExceptions.Create("صندوق", "عنوان");
    }
}
