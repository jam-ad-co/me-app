using Microsoft.EntityFrameworkCore;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;
using App.Core.Domain.Accounting.Accounts;

namespace App.Infrastructures.Persistence.Entities.Accounting.Accounts
{
    [ServiceRegistration(serviceType: typeof(IAccountsRepository), lifetime: ServiceLifetime.Scoped)]
    public class AccountsRepository : Repository<Account, short>, IAccountsRepository
    {
        public AccountsRepository(ApplicationDbContext applicationDbContext)
            : base(applicationDbContext)
        {
        }

        public override async Task<Account> GetAsync(short id, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Accounts
                .Include(x => x.Children)
                .Include(x => x.Parent)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short)await ApplicationDbContext.GenerateNextSequenceAsync<Account>(cancellationToken);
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
