using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.Units
{
    public static class UnitExceptions
    {
        public static FieldConflictException UnitTitleConflictException()
            => FieldConflictException.Create("واحد اندازه‌گیری", "عنوان");
    }
}
