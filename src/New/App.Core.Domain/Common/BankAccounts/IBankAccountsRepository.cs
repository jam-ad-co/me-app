using App.Shared.Domain;

namespace App.Core.Domain.Common.BankAccounts
{
    public interface IBankAccountsRepository : IRepository<BankAccount, int>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
