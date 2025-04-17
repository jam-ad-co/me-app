using App.Core.Domain.Common.BankAccountTransactions;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.BankAccountTransactions
{
    [ServiceRegistration(serviceType: typeof(IBankAccountTransactionRepository), lifetime: ServiceLifetime.Scoped)]
    public class BankAccountTransactionRepository : Repository<BankAccountTransaction, long>, IBankAccountTransactionRepository
    {
        public BankAccountTransactionRepository(ApplicationDbContext applicationDbContext)
            : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextSequenceAsync<BankAccountTransaction>(cancellationToken);
        }

        public async Task<bool> ExistsAsync(BankAccountTransactionType type, long referenceId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BankAccountTransactions
                .AnyAsync(x => x.ReferenceId == referenceId && x.Type == type, cancellationToken);
        }

        public async Task<BankAccountTransaction> GetByReferenceAsync(BankAccountTransactionType type, long referenceId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BankAccountTransactions
                .FirstOrDefaultAsync(x => x.ReferenceId == referenceId && x.Type == type, cancellationToken);
        }
    }
}
