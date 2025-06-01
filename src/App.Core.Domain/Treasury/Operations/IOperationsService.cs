using App.Core.Domain.Accounting.DetailedAccounts;

namespace App.Core.Domain.Treasury.Operations
{
    public interface IOperationsService
    {
        Task<(Operation, DetailedAccount)> ValidateAsync(short operationId, int detailedAccountId, CancellationToken cancellationToken = default);
    }
}
