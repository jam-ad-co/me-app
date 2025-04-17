namespace App.Core.Domain.Accounting.Accounts
{
    public interface IAccountsRepository : IRepository<Account, short>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken);
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken);
    }
}
