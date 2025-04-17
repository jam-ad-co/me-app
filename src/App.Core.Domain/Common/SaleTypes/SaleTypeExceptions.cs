using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.SaleTypes.Entities
{
    public static class SaleTypeExceptions
    {
        public static FieldConflictExceptions SaleTypeTitleConflictException()
            => FieldConflictExceptions.Create("نوع فروش", "عنوان");
    }
}
