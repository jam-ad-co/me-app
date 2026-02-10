using App.Shared.Domain;

namespace App.Core.Domain.Inventory.WarehouseReceipts
{
    public interface IWarehouseReceiptRepository : INumberedEntityRepository<WarehouseReceipt, long> 
    {
        Task<bool> ExistsOpeningForYearAsync(short fiscalPeriodId, int warehouseId, CancellationToken cancellationToken = default);
        Task<bool> HasStocktakingConflictAsync(DateOnly issueData, int warehouseId, CancellationToken cancellationToken = default);
    }
}
