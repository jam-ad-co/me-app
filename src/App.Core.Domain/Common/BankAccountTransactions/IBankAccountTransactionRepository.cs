namespace App.Core.Domain.Common.BankAccountTransactions
{
    public interface IBankAccountTransactionRepository : IRepository<BankAccountTransaction, long>
    {
        Task<bool> ExistsAsync(BankAccountTransactionType type, long referenceId, CancellationToken cancellationToken = default);
        Task<BankAccountTransaction> GetByReferenceAsync(BankAccountTransactionType type, long referenceId, CancellationToken cancellationToken = default);
    }

}
