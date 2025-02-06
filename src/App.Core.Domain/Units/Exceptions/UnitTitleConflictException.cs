using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Units.Exceptions
{
    public class UnitTitleConflictException : FieldConflictExceptions
    {
        public UnitTitleConflictException()
            : base("واحد اندازه‌گیری", "عنوان")
        {
        }
    }
}
