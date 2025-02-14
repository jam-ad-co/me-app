using App.Core.Domain.Accounting.Accounts.Entities;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Accounting.Accounts.Contracts;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Accounting.Accounts
{
    [ServiceRegistration(serviceType: typeof(IAccountsRepository), lifetime: ServiceLifetime.Scoped)]
    public class AccountsRepository : Repository<Account, long>, IAccountsRepository
    {
        public AccountsRepository(ApplicationDbContext applicationDbContext)
            : base(applicationDbContext)
        {
        }

        public override async Task<Account> GetAsync(long id, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Accounts
                .Include(x => x.Children)
                .Include(x => x.Parent)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextIdAsync(cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(a => a.Code == code, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(a => a.Title == title, cancellationToken);
        }
    }

}
