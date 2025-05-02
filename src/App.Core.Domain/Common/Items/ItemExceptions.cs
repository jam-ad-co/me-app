using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.Items
{
    public static class ItemExceptions
    {
        public static FieldConflictExceptions ItemTitleConflictException() =>
            FieldConflictExceptions.Create("کالا", "عنوان");

        public static FieldConflictExceptions ItemCodeConflictException(string code) =>
            FieldConflictExceptions.Create("کالا", $"({code}) کد");
    }
}
