using App.Core.Domain.Exceptions;

namespace App.Core.Domain.SaleTypes.Exceptions
{
    public class SaleTypeTitleConflictException : FieldConflictExceptions
    {
        public SaleTypeTitleConflictException()
            : base("نوع فروش", "عنوان")
        {
        }
    }
}
