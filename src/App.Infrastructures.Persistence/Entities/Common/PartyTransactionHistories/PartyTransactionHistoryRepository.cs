using App.Core.Domain.Common.PartyTransactionHistories;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.PartyTransactionHistories
{
    [ServiceRegistration(serviceType: typeof(IPartyTransactionHistoryRepository), lifetime: ServiceLifetime.Scoped)]
    public class PartyTransactionHistoryRepository : Repository<PartyTransactionHistory, long>, IPartyTransactionHistoryRepository
    {
        public PartyTransactionHistoryRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextSequenceAsync<PartyTransactionHistory>(cancellationToken);
        }

        public async Task<bool> ReferenceExistsAsync(PartyTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.PartyTransactionHistories
                .AnyAsync(x => x.Type == type && x.ReferenceId == referenceId, cancellationToken);
        }

        public async Task<PartyTransactionHistory> GetByReferenceAsync(PartyTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.PartyTransactionHistories
                .FirstOrDefaultAsync(x => x.Type == type && x.ReferenceId == referenceId, cancellationToken);
        }
    }
}
