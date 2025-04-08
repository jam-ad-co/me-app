using App.Core.Domain.BankAccounts.Contracts;
using App.Core.Domain.BankAccounts.Entities;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.BankAccounts
{
    [ServiceRegistration(serviceType: typeof(IBankAccountsRespository), lifetime: ServiceLifetime.Scoped)]
    public class BankAccountsRepository : Repository<BankAccount, long>, IBankAccountsRespository
    {
        public BankAccountsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(long currentId, string code, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(x => x.Id == currentId  && x.Code == code, cancellationToken);
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextIdAsync(cancellationToken);
        }
    }
}
