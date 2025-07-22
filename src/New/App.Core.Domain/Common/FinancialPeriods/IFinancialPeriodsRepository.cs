using App.Shared.Domain;

namespace App.Core.Domain.Common.FinancialPeriods
{
    public interface IFinancialPeriodsRepository : IRepository<FinancialPeriod, short>
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
        Task<bool> HasDateRangeOverlapAsync(DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default);
    }
}
