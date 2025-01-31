using App.Core.Domain.Units.Entities;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Units.Contracts;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Units
{
    [ServiceRegistration(serviceType: typeof(IUnitsRepository), lifetime: ServiceLifetime.Scoped)]
    public class UnitsRepository : Repository<Unit, long>, IUnitsRepository
    {
        public UnitsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextIdAsync(cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Units
                .AnyAsync(x => x.Title == title, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(long currentId, string newTitle, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Units
                .AnyAsync(x => x.Title == newTitle && x.Id != currentId, cancellationToken);
        }
    }

}
