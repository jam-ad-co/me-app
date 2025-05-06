using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.SaleTypes.Entities
{
    public static class SaleTypeExceptions
    {
        public static FieldConflictException SaleTypeTitleConflictException()
            => FieldConflictException.Create("نوع فروش", "عنوان");
    }
}
