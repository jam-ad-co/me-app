using App.Core.Domain.Common.FiscalPeriods;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.FiscalPeriods
{
    [ServiceRegistration(serviceType: typeof(IFiscalPeriodsRepository), lifetime: ServiceLifetime.Scoped)]
    public class FiscalPeriodsRepository : Repository<FiscalPeriod, short>, IFiscalPeriodsRepository
    {
        public FiscalPeriodsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.FiscalPeriods
                .AnyAsync(x => x.Title == title, cancellationToken);
        }

        public async Task<bool> HasDateRangeOverlapAsync(DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.FiscalPeriods
                        .AnyAsync(x => fromDate >= x.FromDate && fromDate <= x.ToDate || toDate >= x.FromDate && toDate <= x.ToDate, cancellationToken);
        }

        public async Task<bool> ExistsAnyPeriodAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.FiscalPeriods
                .AnyAsync(cancellationToken);
        }
    }
}
