using App.Shared.Domain;

namespace App.Core.Domain.Trade.SalesProformaInvoices
{
    public interface ISalesProformaInvoicesRepository : INumberedEntityRepository<SalesProformaInvoice, long>
    {
    }
}
