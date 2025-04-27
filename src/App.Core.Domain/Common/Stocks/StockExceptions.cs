using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.Stocks
{
    public static class StockExceptions
    {
        public static FieldConflictExceptions StockCodeConflictException() => FieldConflictExceptions.Create("انبار", "کد");

        public static FieldConflictExceptions StockTitleConflictException() => FieldConflictExceptions.Create("انبار", "عنوان");
    }

}
