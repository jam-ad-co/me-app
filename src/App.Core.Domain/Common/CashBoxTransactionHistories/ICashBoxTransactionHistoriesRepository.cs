using App.Core.Domain.Common.PartyTransactionHistories;

namespace App.Core.Domain.Common.CashBoxTransactionHistories
{
    public interface ICashBoxTransactionHistoriesRepository : IRepository<CashBoxTransactionHistory, long>
    {
        Task<bool> ReferenceExistsAsync(CashBoxTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default);
        Task<CashBoxTransactionHistory> GetByReferenceAsync(CashBoxTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default);
    }
}
