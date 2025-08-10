using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.Warehouses
{
    public static class WarehouseExceptions
    {
        public static FieldConflictException WarehouseCodeConflictException() 
            => FieldConflictException.Create("انبار", "کد");

        public static FieldConflictException WarehouseTitleConflictException() 
            => FieldConflictException.Create("انبار", "عنوان");
    }

}
