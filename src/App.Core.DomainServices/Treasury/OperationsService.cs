using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Exceptions;
using App.Core.Domain.Treasury.Operations;
using App.Framework.DI;
using App.Framework.Validation.Throw;
using Microsoft.Extensions.DependencyInjection;

namespace App.Core.DomainServices.Treasury
{
    public interface IOperationsService 
    {
        Task<(Operation, DetailedAccount)> ValidateAsync(short operationId, int detailedAccountId, CancellationToken cancellationToken = default);
    }

    [ServiceRegistration(typeof(IOperationsService), ServiceLifetime.Scoped)]
    public class OperationsService : IOperationsService
    {
        private readonly IOperationsRepository operationsRepository;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public OperationsService(IOperationsRepository operationsRepository,
            IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.operationsRepository = operationsRepository;
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public async Task<(Operation, DetailedAccount)> ValidateAsync(short operationId, int detailedAccountId, CancellationToken cancellationToken = default)
        {
            var operation = await operationsRepository.GetAsync(operationId, cancellationToken);
            (operation is null || !operation.IsActive).IfTrue()
                .Throw(BusinessException.Create("عملیات انتخاب شده معتبر نیست."));

            var account = await detailedAccountsRepository.GetAsync(detailedAccountId, cancellationToken);
            (account is null || operation.DetailedAccountType != account.Type).IfTrue()
                .Throw(BusinessException.Create("حسابی که برای عملیات انتخاب شده معتبر نیست."));

            return (operation, account);
        }
    }
}
