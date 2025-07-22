using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.Units
{
    public static class UnitExceptions
    {
        public static FieldConflictException UnitTitleConflictException() 
            => FieldConflictException.Create("واحداندازه‌گیری", "عنوان");
    }
}
