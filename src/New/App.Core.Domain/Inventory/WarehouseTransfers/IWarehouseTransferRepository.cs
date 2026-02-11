using App.Shared.Domain;

namespace App.Core.Domain.Inventory.WarehouseTransfers
{
    public interface IWarehouseTransferRepository : INumberedEntityRepository<WarehouseTransfer, long> 
    {
    }
}
