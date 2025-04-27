using App.Core.Domain.Common.BankTransactionHistories;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.BankTransactionHistories
{
    [ServiceRegistration(serviceType: typeof(IBankTransactionHistoriesRepository), lifetime: ServiceLifetime.Scoped)]
    public class BankTransactionHistoriesRepository : Repository<BankTransactionHistory, long>, IBankTransactionHistoriesRepository
    {
        public BankTransactionHistoriesRepository(ApplicationDbContext applicationDbContext)
            : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextSequenceAsync<BankTransactionHistory>(cancellationToken);
        }

        public async Task<bool> ReferenceExistsAsync(BankTransactionType type, long referenceId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BankTransactionHistories
                .AnyAsync(x => x.ReferenceId == referenceId && x.Type == type, cancellationToken);
        }

        public async Task<BankTransactionHistory> GetByReferenceAsync(BankTransactionType type, long referenceId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BankTransactionHistories
                .FirstOrDefaultAsync(x => x.ReferenceId == referenceId && x.Type == type, cancellationToken);
        }
    }
}
