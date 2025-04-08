using App.Core.Domain.BankAccounts.Entities;

namespace App.Core.Domain.BankAccounts.Contracts
{
    public interface IBankAccountsRespository : IRepository<BankAccount, long>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> CodeExistsAsync(long currentId, string code, CancellationToken cancellationToken = default);
    }
}
