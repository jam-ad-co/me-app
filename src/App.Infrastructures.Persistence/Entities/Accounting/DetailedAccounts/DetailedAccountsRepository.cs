using App.Core.Domain.Accounting.DetailedAccounts;
using App.Framework.DI;
using App.Infrastructures.Persistence;
using App.Infrastructures.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

[ServiceRegistration(serviceType: typeof(IDetailedAccountsRepository), lifetime: ServiceLifetime.Scoped)]
public class DetailedAccountsRepository : Repository<DetailedAccount, int>, IDetailedAccountsRepository
{
    public DetailedAccountsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
    {
    }

    public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
    {
        return await ApplicationDbContext.DetailedAccounts
            .AnyAsync(x => x.Code == code, cancellationToken);
    }

    public override async Task<int> GenerateNextIdAsync(CancellationToken cancellationToken = default)
    {
        return (int)await ApplicationDbContext.GenerateNextSequenceAsync<DetailedAccount>(cancellationToken);
    }
}