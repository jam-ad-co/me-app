using App.Core.Domain.Accounting.DetailedAccounts.Contracts;
using App.Core.Domain.Accounting.DetailedAccounts.Entites;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Accounting.DetailedAccounts
{
    [ServiceRegistration(serviceType: typeof(IDetailedAccountsRepository), lifetime: ServiceLifetime.Scoped)]
    public class DetailedAccountsRepository : Repository<DetailedAccount, long>, IDetailedAccountsRepository
    {
        public DetailedAccountsRepository(ApplicationDbContext applicationDbContext) 
            : base(applicationDbContext)
        {
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(long currentId, string code, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(x => x.Id == currentId && x.Code == code, cancellationToken);
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextIdAsync(cancellationToken);
        }
    }
}
