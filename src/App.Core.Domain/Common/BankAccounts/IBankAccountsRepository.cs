namespace App.Core.Domain.Common.BankAccounts
{
    public interface IBankAccountsRepository : IRepository<BankAccount, short>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(string code, CancellationToken cancellationToken = default);
    }
}
