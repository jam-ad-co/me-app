using App.Framework.Exceptions;

namespace App.Core.Domain.Units.Exceptions
{
    public class UnitTitleConflictException : ConflictException
    {
        public UnitTitleConflictException()
            : base("واحد اندازه‌گیری دیگری با همین عنوان وجود دارد.")
        {
        }

        public static UnitTitleConflictException Create() => new UnitTitleConflictException();
    }
}
