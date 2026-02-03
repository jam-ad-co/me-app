using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.Expenses
{
    public static class ExpenseExceptions
    {
        public static FieldConflictException CodeConflictException()
            => FieldConflictException.Create("مرکز هزینه", "کد");

        public static FieldConflictException TitleConflictException()
            => FieldConflictException.Create("مرکز هزینه", "عنوان");
    }
}
