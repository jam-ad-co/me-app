using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.ApplicationServices.Common.PartyTransactionHistories.Commands;
using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.PartyTransactionHistories;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.Parties
{
    public class CreatedEventHandler : IEntityCreatedHandler<Party>
    {
        private readonly CommandPipeline commandPipeline;
        private readonly IFinancialPeriodsRepository financialPeriodsRepository;
        private readonly ApplicationRequestContext applicationRequestContext;

        public CreatedEventHandler(CommandPipeline commandPipeline,
            IFinancialPeriodsRepository financialPeriodsRepository,
            ApplicationRequestContext applicationRequestContext)
        {
            this.commandPipeline = commandPipeline;
            this.financialPeriodsRepository = financialPeriodsRepository;
            this.applicationRequestContext = applicationRequestContext;
        }

        public async Task HandleAsync(EntityCreated<Party> domainEvent, CancellationToken cancellationToken = default)
        {
            await CreateDetailedAccountCommand(domainEvent, cancellationToken);
            await CreatePartyOpeningTransaction(domainEvent, cancellationToken);
        }

        private async Task CreateDetailedAccountCommand(EntityCreated<Party> domainEvent, CancellationToken cancellationToken = default)
        {
            var party = domainEvent.Entity;

            var command = new CreateDetailedAccountCommand(party.DetailedAccountId, party.Code, party.DisplayName,
                DetailedAccountType.Party, party.IsActive, party.Id);

            await commandPipeline.SendAsync(command, cancellationToken);
        }

        private async Task CreatePartyOpeningTransaction(EntityCreated<Party> domainEvent, CancellationToken cancellationToken = default)
        {
            var party = domainEvent.Entity;

            var openingBalanace = party.OpeningBalances.FirstOrDefault(x => x.IsFeedFromClosingOperation == false);
            if (openingBalanace is null)
                return;

            var financialPeriod = await financialPeriodsRepository.GetAsync(openingBalanace.FinancialPeriodId, cancellationToken);

            var command = new CreatePartyTransactionHistoryCommand(party.Id, financialPeriod.FromDate, "وضعیت اول دوره", 
                openingBalanace.Debit, openingBalanace.Credit, PartyTransactionHistoryType.Opening, party.Id, financialPeriod.Id);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
