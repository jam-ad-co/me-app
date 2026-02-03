using App.Shared.Domain;

namespace App.Core.Domain.Common.Expenses
{
    public interface IExpensesRepository : ICodedEntityRepository<Expense, int> 
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
