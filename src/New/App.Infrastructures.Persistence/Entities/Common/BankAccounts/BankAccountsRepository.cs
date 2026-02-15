using App.Core.Domain.Common.BankAccounts;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.BankAccounts
{
    [ServiceRegistration(serviceType: typeof(IBankAccountRepository), lifetime: ServiceLifetime.Scoped)]
    public class BankAccountsRepository : CodedEntityRepository<BankAccount, int>, IBankAccountRepository
    {
        public BankAccountsRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return ApplicationDbContext.BankAccounts
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
