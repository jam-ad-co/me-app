namespace App.Core.Domain.Common.CashBoxTransactionHistories
{
    public interface ICashBoxTransactionHistoriesRepository : IRepository<CashBoxTransactionHistory, long>
    {
        Task<bool> ReferenceExistsAsync(CashBoxTransactionType type, long referenceId, CancellationToken cancellationToken = default);
        Task<CashBoxTransactionHistory> GetByReferenceAsync(CashBoxTransactionType type, long referenceId, CancellationToken cancellationToken = default);
    }
}
