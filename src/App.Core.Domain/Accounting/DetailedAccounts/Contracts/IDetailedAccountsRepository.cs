using App.Core.Domain.Accounting.DetailedAccounts.Entites;

namespace App.Core.Domain.Accounting.DetailedAccounts.Contracts
{
    public interface IDetailedAccountsRepository : IRepository<DetailedAccount, long>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> CodeExistsAsync(long currentId, string code, CancellationToken cancellationToken = default);
    }
}
