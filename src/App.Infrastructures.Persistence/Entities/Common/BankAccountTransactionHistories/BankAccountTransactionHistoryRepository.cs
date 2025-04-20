using App.Core.Domain.Common.BankAccountTransactionHistories;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.BankAccountTransactionHistories
{
    [ServiceRegistration(serviceType: typeof(IBankAccountTransactionHistoryRepository), lifetime: ServiceLifetime.Scoped)]
    public class BankAccountTransactionHistoryRepository : Repository<BankAccountTransactionHistory, long>, IBankAccountTransactionHistoryRepository
    {
        public BankAccountTransactionHistoryRepository(ApplicationDbContext applicationDbContext)
            : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextSequenceAsync<BankAccountTransactionHistory>(cancellationToken);
        }

        public async Task<bool> ReferenceExistsAsync(BankAccountTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BankAccountTransactionHistories
                .AnyAsync(x => x.ReferenceId == referenceId && x.Type == type, cancellationToken);
        }

        public async Task<BankAccountTransactionHistory> GetByReferenceAsync(BankAccountTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BankAccountTransactionHistories
                .FirstOrDefaultAsync(x => x.ReferenceId == referenceId && x.Type == type, cancellationToken);
        }
    }
}
