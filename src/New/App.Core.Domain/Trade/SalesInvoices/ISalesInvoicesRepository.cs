using App.Shared.Domain;

namespace App.Core.Domain.Trade.SalesInvoices
{
    public interface ISalesInvoicesRepository : INumberedEntityRepository<SalesInvoice, long>
    {
    }
}
