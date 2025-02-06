using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Stocks.Exceptions
{
    public class StockTitleConflictException : FieldConflictExceptions
    {
        public StockTitleConflictException()
            : base("انبار", "عنوان")
        {
        }
    }
}
