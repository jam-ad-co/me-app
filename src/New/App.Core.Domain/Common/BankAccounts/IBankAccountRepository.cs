using App.Shared.Domain;

namespace App.Core.Domain.Common.BankAccounts
{
    public interface IBankAccountRepository : ICodedEntityRepository<BankAccount, int>
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
