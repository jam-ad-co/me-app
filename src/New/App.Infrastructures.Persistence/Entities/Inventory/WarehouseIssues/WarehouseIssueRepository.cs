using App.Core.Domain.Inventory.WarehouseIssues;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Inventory.WarehouseIssues
{
    [ServiceRegistration(serviceType: typeof(IWarehouseIssueRepository), lifetime: ServiceLifetime.Scoped)]
    public class WarehouseIssueRepository : NumberedEntityRepository<WarehouseIssue, long>, IWarehouseIssueRepository
    {
        public WarehouseIssueRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
