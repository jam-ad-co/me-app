using App.Shared.Domain;

namespace App.Core.Domain.Sales.Invoices
{
    public interface ISalesInvoicesRepository : IRepositoryForNumberedEntity<SalesInvoice, long>
    {
    }
}
