using App.Core.Domain.Common.FinancialPeriods;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.FinancialPeriods
{
    [ServiceRegistration(serviceType: typeof(IFinancialPeriodsRepository), lifetime: ServiceLifetime.Scoped)]
    public class FinancialPeriodsRepository : Repository<FinancialPeriod, short>, IFinancialPeriodsRepository
    {
        public FinancialPeriodsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short)await ApplicationDbContext.GenerateNextSequenceAsync<FinancialPeriod>(cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.FinancialPeriods
                .AnyAsync(x => x.Title == title, cancellationToken);
        }

        public async Task<bool> HasDateRangeOverlapAsync(DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.FinancialPeriods
                        .AnyAsync(x => fromDate >= x.FromDate && fromDate <= x.ToDate || toDate >= x.FromDate && toDate <= x.ToDate, cancellationToken);
        }
    }
}
