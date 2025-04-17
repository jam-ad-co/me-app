using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.Units
{
    public static class UnitExceptions
    {
        public static FieldConflictExceptions UnitTitleConflictException()
            => FieldConflictExceptions.Create("واحد اندازه‌گیری", "عنوان");
    }
}
