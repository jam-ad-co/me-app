using App.Core.Domain.Stocks.Contracts;
using App.Core.Domain.Stocks.Entites;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Stocks
{
    [ServiceRegistration(serviceType: typeof(IStocksRepository), lifetime: ServiceLifetime.Scoped)]
    public class StocksRepository : Repository<Stock, long>, IStocksRepository
    {
        public StocksRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextIdAsync(cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken)
        {
            return await ApplicationDbContext.Stocks
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(long currentId, string newCode, CancellationToken cancellationToken)
        {
            return await ApplicationDbContext.Stocks
                .AnyAsync(x => x.Code == newCode && x.Id != currentId, cancellationToken);
        }

        public async Task<Stock> GetDefaultAsync(CancellationToken cancellationToken)
        {
            return await ApplicationDbContext.Stocks
                .FirstOrDefaultAsync(x => x.IsDefault, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Stocks
                .AnyAsync(x => x.Title == title, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(long currentId, string newTitle, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Stocks
                .AnyAsync(x => x.Title == newTitle && x.Id != currentId, cancellationToken);
        }
    }

}
