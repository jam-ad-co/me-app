using Microsoft.EntityFrameworkCore;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;
using App.Core.Domain.Common.Units;

namespace App.Infrastructures.Persistence.Entities.Common.Units
{
    [ServiceRegistration(serviceType: typeof(IUnitsRepository), lifetime: ServiceLifetime.Scoped)]
    public class UnitsRepository : Repository<Unit, short>, IUnitsRepository
    {
        public UnitsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short) await ApplicationDbContext.GenerateNextSequenceAsync<Unit>(cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Units
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
