using App.Core.Domain.Common.CashBoxes;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.CashBoxes
{

    [ServiceRegistration(serviceType: typeof(ICashBoxesRepository), lifetime: ServiceLifetime.Scoped)]
    public class CashBoxesRepository : Repository<CashBox, short>, ICashBoxesRepository
    {
        public CashBoxesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short)await ApplicationDbContext.GenerateNextSequenceAsync<CashBox>(cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.CashBoxes
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.CashBoxes
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
