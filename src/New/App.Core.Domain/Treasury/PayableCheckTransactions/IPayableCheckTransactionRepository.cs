using App.Shared.Domain;

namespace App.Core.Domain.Treasury.PayableCheckTransactions
{
    public interface IPayableCheckTransactionRepository : INumberedEntityRepository<PayableCheckTransaction, long>
    {
    }
}
