using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Inventory.WarehouseIssues
{
    public static class WarehouseIssueExceptions
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("خروج انبار", "شماره");
    }
}
