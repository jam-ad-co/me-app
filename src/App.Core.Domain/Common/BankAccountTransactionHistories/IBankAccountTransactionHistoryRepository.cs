namespace App.Core.Domain.Common.BankAccountTransactionHistories
{
    public interface IBankAccountTransactionHistoryRepository : IRepository<BankAccountTransactionHistory, long>
    {
        Task<bool> ReferenceExistsAsync(BankAccountTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default);
        Task<BankAccountTransactionHistory> GetByReferenceAsync(BankAccountTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default);
    }

}
