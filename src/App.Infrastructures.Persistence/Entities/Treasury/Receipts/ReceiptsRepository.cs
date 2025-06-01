using App.Core.Domain.Treasury.Receipts;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.Receipts
{
    [ServiceRegistration(serviceType: typeof(IReceiptsRepository), lifetime: ServiceLifetime.Scoped)]
    public class ReceiptsRepository : Repository<Receipt, long>, IReceiptsRepository
    {
        public ReceiptsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<Receipt> GetAsync(long id, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Receipts
                .Include(x => x.Cashes)
                .Include(x => x.Banks)
                .Include(x => x.Poses)
                .Include(x => x.Cheques)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextSequenceAsync<Receipt>(cancellationToken);
        }
    }
}
