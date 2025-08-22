using App.Shared.Domain;

namespace App.Core.Domain.Common.FiscalPeriods
{
    public interface IFiscalPeriodsRepository : IRepository<FiscalPeriod, short>
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
        Task<bool> HasDateRangeOverlapAsync(DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default);
        Task<bool> ExistsAnyPeriodAsync(CancellationToken cancellationToken = default);
    }
}
