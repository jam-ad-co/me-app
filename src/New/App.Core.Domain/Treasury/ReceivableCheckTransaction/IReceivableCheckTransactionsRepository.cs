using App.Shared.Domain;

namespace App.Core.Domain.Treasury.ReceivableCheckBankings
{
    public interface IReceivableCheckTransactionsRepository : INumberedEntityRepository<ReceivableCheckTransaction, long> 
    {
    }
}
