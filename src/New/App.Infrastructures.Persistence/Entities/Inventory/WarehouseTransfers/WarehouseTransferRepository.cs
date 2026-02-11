using App.Core.Domain.Inventory.WarehouseTransfers;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Inventory.WarehouseTransfers
{
    [ServiceRegistration(serviceType: typeof(IWarehouseTransferRepository), lifetime: ServiceLifetime.Scoped)]
    public class WarehouseTransferRepository : NumberedEntityRepository<WarehouseTransfer, long>, IWarehouseTransferRepository
    {
        public WarehouseTransferRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
