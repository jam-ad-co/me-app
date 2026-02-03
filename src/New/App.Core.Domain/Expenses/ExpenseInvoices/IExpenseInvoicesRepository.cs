using App.Shared.Domain;

namespace App.Core.Domain.Expenses.ExpenseInvoices
{
    public interface IExpenseInvoicesRepository : INumberedEntityRepository<ExpenseInvoice, long> 
    {
    }
}
