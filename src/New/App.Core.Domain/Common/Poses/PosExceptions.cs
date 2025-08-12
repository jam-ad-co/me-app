using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.Poses
{
    public static class PosExceptions
    {
        public static FieldConflictException PosCodeConflictException() 
            => FieldConflictException.Create("دستگاه کارت‌ خوان", "کد");

        public static FieldConflictException PosTitleConflictException() 
            => FieldConflictException.Create("دستگاه کارت خوان", "عنوان");
    }
}
