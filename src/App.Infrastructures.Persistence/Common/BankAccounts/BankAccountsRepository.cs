using App.Core.Domain.Common.BankAccounts;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Common.BankAccounts
{
    [ServiceRegistration(serviceType: typeof(IBankAccountsRepository), lifetime: ServiceLifetime.Scoped)]
    public class BankAccountsRepository : Repository<BankAccount, short>, IBankAccountsRepository
    {
        public BankAccountsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BankAccounts.NextAsync(x => x.Id, cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BankAccounts
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(string newCode, short currentId, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BankAccounts
                .AnyAsync(x => x.Code == newCode && x.Id != currentId, cancellationToken);
        }
    }
}
