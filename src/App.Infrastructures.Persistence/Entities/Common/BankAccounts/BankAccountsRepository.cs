using App.Core.Domain.Common.BankAccounts;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.BankAccounts
{
    [ServiceRegistration(serviceType: typeof(IBankAccountsRepository), lifetime: ServiceLifetime.Scoped)]
    public class BankAccountsRepository : Repository<BankAccount, int>, IBankAccountsRepository
    {
        public BankAccountsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<int> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (int)await ApplicationDbContext.GenerateNextSequenceAsync<BankAccount>(cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BankAccounts
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BankAccounts
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
