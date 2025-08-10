using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.FiscalPeriods
{
    public static class FiscalPeriodExceptions
    {
        public static FieldConflictException FiscalPeriodTitleConflictException() 
            => FieldConflictException.Create("دوره مالی", "عنوان");

        public static BusinessException InvalidDateRangeException() 
            => BusinessException.Create("تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.");

        public static FieldConflictException FiscalPeriodDateRangeConflictException() 
            => FieldConflictException.Create("دوره مالی", "بازه زمانی");
    }
}
