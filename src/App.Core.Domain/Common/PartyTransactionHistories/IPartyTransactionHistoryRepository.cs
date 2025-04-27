namespace App.Core.Domain.Common.PartyTransactionHistories
{
    public interface IPartyTransactionHistoryRepository : IRepository<PartyTransactionHistory, long>
    {
        Task<bool> ReferenceExistsAsync(PartyTransactionType type, long referenceId, CancellationToken cancellationToken = default);
        Task<PartyTransactionHistory> GetByReferenceAsync(PartyTransactionType type, long referenceId, CancellationToken cancellationToken = default);
    }
}
