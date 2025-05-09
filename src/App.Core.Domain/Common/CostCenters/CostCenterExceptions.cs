using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.CostCenters
{
    public static class CostCenterExceptions
    {
        public static FieldConflictException CostCenterCodeConflictException() => FieldConflictException.Create("مرکز هزینه", "کد");
        public static FieldConflictException CostCenterTitleConflictException() => FieldConflictException.Create("مرکز هزینه", "عنوان");
    }
}
