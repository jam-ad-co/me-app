using App.Core.Domain.Expenses.ExpenseInvoices;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Expenses.ExpenseInvoices
{
    [ServiceRegistration(serviceType: typeof(IExpenseInvoicesRepository), lifetime: ServiceLifetime.Scoped)]
    public class ExpenseInvoicesRepository : NumberedEntityRepository<ExpenseInvoice, long>, IExpenseInvoicesRepository
    {
        public ExpenseInvoicesRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
