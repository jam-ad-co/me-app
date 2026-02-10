using App.Core.Domain.Inventory.WarehouseReceipts;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Inventory.WarehouseReceipts
{
    [ServiceRegistration(serviceType: typeof(IWarehouseReceiptRepository), lifetime: ServiceLifetime.Scoped)]
    public class WarehouseReceiptRepository : NumberedEntityRepository<WarehouseReceipt, long>, IWarehouseReceiptRepository
    {
        public WarehouseReceiptRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<bool> ExistsOpeningForYearAsync(short fiscalPeriodId, int warehouseId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.WarehouseReceipts
                .AnyAsync(x => x.FiscalPeriodId == fiscalPeriodId
                    && x.WarehouseId == warehouseId
                    && x.Type == WarehouseReceiptType.Opening);
        }

        public Task<bool> HasStocktakingConflictAsync(DateOnly issueData, int warehouseId, CancellationToken cancellationToken = default)
        {
            //TODO: develop after stocktaking aggreaget
            return Task.FromResult(false);
        }
    }
}
