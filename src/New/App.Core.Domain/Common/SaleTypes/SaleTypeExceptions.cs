using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.SaleTypes
{
    public static class SaleTypeExceptions
    {
        public static FieldConflictException SaleTypeTitleConflictException() 
            => FieldConflictException.Create("نوع فروش", "عنوان");
    }
}
