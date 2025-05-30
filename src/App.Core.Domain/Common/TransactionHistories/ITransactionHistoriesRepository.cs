namespace App.Core.Domain.Common.TransactionHistories
{
    public interface ITransactionHistoriesRepository : IRepository<TransactionHistory, long>
    {
        Task RemoveByDocumentAsync(DocumentType documentType, long documentId);
    }
}
