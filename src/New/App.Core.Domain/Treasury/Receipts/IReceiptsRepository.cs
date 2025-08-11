using App.Shared.Domain;

namespace App.Core.Domain.Treasury.Receipts
{
    public interface IReceiptsRepository : IRepositoryForNumberedEntity<Receipt, long>
    {
    }
}
