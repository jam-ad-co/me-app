using App.Core.Domain.Common.Stocks;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Stocks
{
    [ServiceRegistration(serviceType: typeof(IStocksRepository), lifetime: ServiceLifetime.Scoped)]
    public class StocksRepository : Repository<Stock, short>, IStocksRepository
    {
        public StocksRepository(ApplicationDbContext applicationDbContext)
            : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short)await ApplicationDbContext.GenerateNextSequenceAsync<Stock>(cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Stocks
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Stocks
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
