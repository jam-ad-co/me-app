using App.Core.Domain.Common.Expenses;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Expenses
{
    [ServiceRegistration(serviceType: typeof(IExpensesRepository), lifetime: ServiceLifetime.Scoped)]
    public class ExpensesRepository : CodedEntityRepository<Expense, int>, IExpensesRepository
    {
        public ExpensesRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return ApplicationDbContext.Expenses
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
