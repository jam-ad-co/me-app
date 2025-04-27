using App.Core.Domain.Common.Banks;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Banks
{
    [ServiceRegistration(serviceType: typeof(IBanksRepository), lifetime: ServiceLifetime.Scoped)]
    public class BanksRepository : Repository<Bank, short>, IBanksRepository
    {
        public BanksRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short)await ApplicationDbContext.GenerateNextSequenceAsync<Bank>(cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Banks
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Banks
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
