using App.Core.Domain.Common.Nodes;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Nodes
{
    [ServiceRegistration(serviceType: typeof(INodesRepository), lifetime: ServiceLifetime.Scoped)]
    public class NodesRepository : Repository<Node, int>, INodesRepository
    {
        public NodesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return ApplicationDbContext.Nodes
                .AnyAsync(x => x.Code == code);
        }
    }
}
