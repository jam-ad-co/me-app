using App.Shared.Domain;

namespace App.Core.Domain.Treasury.Receipts
{
    public interface IReceiptsRepository : INumberedEntityRepository<Receipt, long>
    {
    }
}
