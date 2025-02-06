using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Stocks.Exceptions
{
    public class StockCodeConflictException : FieldConflictExceptions
    {
        public StockCodeConflictException()
            : base("انبار", "کد")
        {
        }
    }
}
