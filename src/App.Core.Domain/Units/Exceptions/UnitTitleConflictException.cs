using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Units.Exceptions
{
    public static class UnitExceptions 
    {
        public static FieldConflictExceptions UnitTitleConflictException() => FieldConflictExceptions.Create("واحد اندازه‌گیری", "عنوان");
    }
}
