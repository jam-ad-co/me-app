using App.Core.Domain.Treasury.Reasons;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.Reasons
{
    [ServiceRegistration(serviceType: typeof(IReasonsRepository), lifetime: ServiceLifetime.Scoped)]
    internal class ReasonsRepository : Repository<Reason, short>, IReasonsRepository
    {
        public ReasonsRepository(ApplicationDbContext applicationDbContext)
            : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short)await ApplicationDbContext.GenerateNextSequenceAsync<Reason>(cancellationToken);
        }
    }
}
