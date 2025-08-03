using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.Items
{
    public static class ItemExceptions
    {
        public static FieldConflictException ItemTitleConflictException() =>
            FieldConflictException.Create("کالا", "عنوان");

        public static FieldConflictException ItemCodeConflictException(string code) =>
            FieldConflictException.Create("کالا", $"({code}) کد");
    }
}
