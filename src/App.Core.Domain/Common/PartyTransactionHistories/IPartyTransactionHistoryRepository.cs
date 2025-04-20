namespace App.Core.Domain.Common.PartyTransactionHistories
{
    public interface IPartyTransactionHistoryRepository : IRepository<PartyTransactionHistory, long>
    {
        Task<bool> ReferenceExistsAsync(PartyTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default);
        Task<PartyTransactionHistory> GetByReferenceAsync(PartyTransactionHistoryType type, long referenceId, CancellationToken cancellationToken = default);
    }
}
