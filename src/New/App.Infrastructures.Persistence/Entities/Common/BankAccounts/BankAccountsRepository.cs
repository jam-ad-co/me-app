using App.Core.Domain.Common.BankAccounts;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.BankAccounts
{
    [ServiceRegistration(serviceType: typeof(IBankAccountsRepository), lifetime: ServiceLifetime.Scoped)]
    public class BankAccountsRepository : CodedEntityRepository<BankAccount, int>, IBankAccountsRepository
    {
        public BankAccountsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return ApplicationDbContext.BankAccounts
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
