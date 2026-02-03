using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.CostCenters
{
    public static class CostCenterExceptions
    {
        public static FieldConflictException CodeConflictException()
            => FieldConflictException.Create("مرکز هزینه", "کد");

        public static FieldConflictException TitleConflictException()
            => FieldConflictException.Create("مرکز هزینه", "عنوان");
    }
}
