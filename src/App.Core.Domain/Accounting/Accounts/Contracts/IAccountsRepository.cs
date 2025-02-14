using App.Core.Domain.Accounting.Accounts.Entities;

namespace App.Core.Domain.Accounting.Accounts.Contracts
{
    public interface IAccountsRepository : IRepository<Account, long>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken);
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken);
    }
}
