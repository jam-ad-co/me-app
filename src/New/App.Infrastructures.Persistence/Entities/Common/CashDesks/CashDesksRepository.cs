using App.Core.Domain.Common.CashDesks;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.CashDesks
{
    [ServiceRegistration(serviceType: typeof(ICashDesksRepository), lifetime: ServiceLifetime.Scoped)]
    public class CashDesksRepository : Repository<CashDesk, int>, ICashDesksRepository
    {
        public CashDesksRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return ApplicationDbContext.CashDesks
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return ApplicationDbContext.CashDesks
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
