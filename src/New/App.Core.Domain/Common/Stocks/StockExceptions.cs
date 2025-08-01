using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.Stocks
{
    public static class StockExceptions
    {
        public static FieldConflictException StockCodeConflictException() 
            => FieldConflictException.Create("انبار", "کد");

        public static FieldConflictException StockTitleConflictException() 
            => FieldConflictException.Create("انبار", "عنوان");
    }

}
