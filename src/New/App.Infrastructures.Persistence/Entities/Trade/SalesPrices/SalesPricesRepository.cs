using App.Core.Domain.Trade.SalesPrices;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Trade.SalesPrices
{
    [ServiceRegistration(serviceType: typeof(ISalesPricesRepository), lifetime: ServiceLifetime.Scoped)]
    public class SalesPricesRepository : Repository<SalesPrice, long>, ISalesPricesRepository
    {
        public SalesPricesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<SalesPrice> GetAsync(int itemId, short saleTypeId, short unitId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.SalesPrices
                .FirstOrDefaultAsync(x => x.ItemId == itemId
                    && x.SaleTypeId == saleTypeId
                    && x.UnitId == unitId, cancellationToken);
        }
    }
}
