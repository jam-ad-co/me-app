using App.Shared.Domain;

namespace App.Core.Domain.Sales.SalesInvoices
{
    public interface ISalesInvoicesRepository : IRepositoryForNumberedEntity<SalesInvoice, long>
    {
    }
}
