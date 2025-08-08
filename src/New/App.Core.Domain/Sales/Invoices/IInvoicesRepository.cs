using App.Shared.Domain;

namespace App.Core.Domain.Sales.Invoices
{
    public interface IInvoicesRepository : IRepositoryForNumberedEntity<Invoice, long>
    {
    }
}
