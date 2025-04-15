namespace App.Core.Domain.Accounting.DetailedAccounts
{
    public interface IDetailedAccountsRepository : IRepository<DetailedAccount, int>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
    }
}
