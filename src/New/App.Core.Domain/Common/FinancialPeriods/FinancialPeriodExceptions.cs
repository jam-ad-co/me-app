using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.FinancialPeriods
{
    public static class FinancialPeriodExceptions
    {
        public static FieldConflictException FinancialPeriodTitleConflictException() 
            => FieldConflictException.Create("دوره مالی", "عنوان");

        public static BusinessException InvalidDateRangeException() 
            => BusinessException.Create("تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.");

        public static FieldConflictException FinancialPeriodDateRangeConflictException() 
            => FieldConflictException.Create("دوره مالی", "بازه زمانی");
    }
}
