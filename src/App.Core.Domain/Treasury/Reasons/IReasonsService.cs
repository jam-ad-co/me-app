using App.Core.Domain.Accounting.DetailedAccounts;

namespace App.Core.Domain.Treasury.Reasons
{
    public interface IReasonsService
    {
        Task<(Reason, DetailedAccount)> ValidateAsync(short reasonId, int detailedAccountId, CancellationToken cancellationToken = default);
    }
}
