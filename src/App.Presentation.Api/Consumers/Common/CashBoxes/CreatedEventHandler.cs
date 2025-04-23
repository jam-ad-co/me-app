using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.ApplicationServices.Common.CreateCashBoxTransactionHistories.Commands;
using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.CashBoxes;
using App.Core.Domain.Common.CashBoxTransactionHistories;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.CashBoxes
{
    public class CreatedEventHandler : IEntityCreatedHandler<CashBox>
    {
        private readonly CommandPipeline commandPipeline;
        private readonly ApplicationRequestContext applicationRequestContext;

        public CreatedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityCreated<CashBox> domainEvent, CancellationToken cancellationToken = default)
        {
            await CreateDetailedAccountCommand(domainEvent, cancellationToken);
            await CreateCashBoxOpeningTransaction(domainEvent, cancellationToken);
        }

        private async Task CreateDetailedAccountCommand(EntityCreated<CashBox> domainEvent, CancellationToken cancellationToken = default)
        {
            var cashBox = domainEvent.Entity;

            var command = new CreateDetailedAccountCommand(cashBox.DetailedAccountId, cashBox.Code, cashBox.Title,
                DetailedAccountType.CashBox, cashBox.IsActive, cashBox.Id);

            await commandPipeline.SendAsync(command, cancellationToken);
        }

        private async Task CreateCashBoxOpeningTransaction(EntityCreated<CashBox> domainEvent, CancellationToken cancellationToken = default)
        {
            var cashBox = domainEvent.Entity;

            var openingBalanace = cashBox.OpeningBalances.FirstOrDefault(x => x.IsFeedFromClosingOperation == false);
            if (openingBalanace is null)
                return;

            var command = new CreateCashBoxTransactionHistoryCommand(cashBox.Id, openingBalanace.OpeningDate, "موجودی اول دوره",
                openingBalanace.OpeningBalance, 0, CashBoxTransactionHistoryType.Opening, cashBox.Id, openingBalanace.FinancialPeriodId);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
