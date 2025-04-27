namespace App.Core.Domain.Common.BankTransactionHistories
{
    public interface IBankTransactionHistoriesRepository : IRepository<BankTransactionHistory, long>
    {
        Task<bool> ReferenceExistsAsync(BankTransactionType type, long referenceId, CancellationToken cancellationToken = default);
        Task<BankTransactionHistory> GetByReferenceAsync(BankTransactionType type, long referenceId, CancellationToken cancellationToken = default);
    }
}
