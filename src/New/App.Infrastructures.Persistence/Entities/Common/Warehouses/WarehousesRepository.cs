using App.Core.Domain.Common.Warehouses;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Warehouses
{
    [ServiceRegistration(serviceType: typeof(IWarehousesRepository), lifetime: ServiceLifetime.Scoped)]
    public class WarehousesRepository : Repository<Warehouse, short>, IWarehousesRepository
    {
        public WarehousesRepository(ApplicationDbContext applicationDbContext)
            : base(applicationDbContext)
        {
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Warehouses
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Warehouses
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
