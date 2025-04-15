using App.Core.ApplicationServices.Common.BankAccountTransactions.Commands;
using App.Core.ApplicationsServices;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.BankAccountTransactions;
using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Common.BankAccountTransactions.EventHandlers
{
    public class BankAccountCreatedEventHandler : IEntityCreatedHandler<BankAccount>
    {
        private readonly CommandPipeline commandPipeline;
        private readonly IFinancialPeriodsRepository financialPeriodsRepository;
        private readonly ApplicationRequestContext applicationRequestContext;

        public BankAccountCreatedEventHandler(CommandPipeline commandPipeline,
            IFinancialPeriodsRepository financialPeriodsRepository,
            ApplicationRequestContext applicationRequestContext)
        {
            this.commandPipeline = commandPipeline;
            this.financialPeriodsRepository = financialPeriodsRepository;
            this.applicationRequestContext = applicationRequestContext;
        }

        public async Task HandleAsync(EntityCreated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
        {
            var bankAccount = domainEvent.Entity;
            var financialPeriod = await financialPeriodsRepository.GetAsync(applicationRequestContext.FinancialPeriodId, cancellationToken);

            var command = new CreateBankAccountTransactionCommand(bankAccount.Id, financialPeriod.FromDate, "موجودی اولیه", 
                bankAccount.OpeningBalance, 0, BankAccountTransactionType.Opening, bankAccount.Id, financialPeriod.Id);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
