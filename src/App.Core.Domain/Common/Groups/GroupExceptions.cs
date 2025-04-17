using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.Groups
{
    public static class GroupExceptions
    {
        public static FieldConflictExceptions GroupTitleConflictException() =>
            FieldConflictExceptions.Create("گروه", "عنوان");
    }
}
