using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.CashBoxTransactionHistories;
using App.Core.Domain.Common.PartyTransactionHistories;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.CashBoxTransactionHostories
{
    [ServiceRegistration(serviceType: typeof(ICashBoxTransactionHistoriesRepository), lifetime: ServiceLifetime.Scoped)]
    public class CashBoxTransactionHistoriesRepository : Repository<CashBoxTransactionHistory, long>, ICashBoxTransactionHistoriesRepository
    {
        public CashBoxTransactionHistoriesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextSequenceAsync<CashBoxTransactionHistory>(cancellationToken);
        }

        public async Task<bool> ReferenceExistsAsync(CashBoxTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.CashBoxTransactionHistories
                .AnyAsync(x => x.Type == type && x.ReferenceId == referenceId, cancellationToken);
        }

        public async Task<CashBoxTransactionHistory> GetByReferenceAsync(CashBoxTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.CashBoxTransactionHistories
                .FirstOrDefaultAsync(x => x.Type == type && x.ReferenceId == referenceId, cancellationToken);
        }
    }
}
