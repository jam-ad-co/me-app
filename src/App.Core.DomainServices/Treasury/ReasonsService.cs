using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Exceptions;
using App.Core.Domain.Treasury.Reasons;
using App.Framework.DI;
using App.Framework.Validation.Throw;
using Microsoft.Extensions.DependencyInjection;

namespace App.Core.DomainServices.Treasury
{
    public interface IReasonsService 
    {
        Task<(Reason, DetailedAccount)> ValidateAsync(short reasonId, int detailedAccountId, CancellationToken cancellationToken = default);
    }

    [ServiceRegistration(typeof(IReasonsService), ServiceLifetime.Scoped)]
    public class ReasonsService : IReasonsService
    {
        private readonly IReasonsRepository reasonsRepository;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public ReasonsService(IReasonsRepository reasonsRepository,
            IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.reasonsRepository = reasonsRepository;
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public async Task<(Reason, DetailedAccount)> ValidateAsync(short reasonId, int detailedAccountId, CancellationToken cancellationToken = default)
        {
            var reason = await reasonsRepository.GetAsync(reasonId, cancellationToken);
            (reason is null || !reason.IsActive).IfTrue()
                .Throw(BusinessException.Create("بابت انتخاب شده معتبر نیست."));

            var account = await detailedAccountsRepository.GetAsync(detailedAccountId, cancellationToken);
            (account is null || reason.DetailedAccountType != account.Type).IfTrue()
                .Throw(BusinessException.Create("حسابی که برای بابت انتخاب شده معتبر نیست."));

            return (reason, account);
        }
    }
}
