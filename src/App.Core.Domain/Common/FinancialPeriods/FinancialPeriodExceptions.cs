using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.FinancialPeriods
{
    public static class FinancialPeriodExceptions
    {
        public static FieldConflictExceptions FinancialPeriodTitleConflictException()
            => FieldConflictExceptions.Create("دوره مالی", "عنوان");

        public static BusinessException InvalidDateRangeException()
            => BusinessException.Create("تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.");

        public static FieldConflictExceptions FinancialPeriodDateRangeConflictException()
            => FieldConflictExceptions.Create("دوره مالی", "بازه زمانی");
    }
}
