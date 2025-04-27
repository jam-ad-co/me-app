using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.ApplicationServices.Common.BankTransactionHistories.Command;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.Banks;
using App.Core.Domain.Common.BankTransactionHistories;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.Banks
{
    public class CreatedEventHandler : IEntityCreatedHandler<Bank>
    {
        private readonly CommandPipeline commandPipeline;

        public CreatedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityCreated<Bank> domainEvent, CancellationToken cancellationToken = default)
        {
            await CreateDetailedAccountCommand(domainEvent, cancellationToken);
            await CreateBankOpeningTransactionHistory(domainEvent, cancellationToken);
        }

        private async Task CreateDetailedAccountCommand(EntityCreated<Bank> domainEvent, CancellationToken cancellationToken = default)
        {
            var bank = domainEvent.Entity;

            var command = new CreateDetailedAccountCommand(bank.DetailedAccountId, bank.Code, bank.Title, 
                DetailedAccountType.BankAccount, bank.IsActive, bank.Id);

            await commandPipeline.SendAsync(command, cancellationToken);
        }

        private async Task CreateBankOpeningTransactionHistory(EntityCreated<Bank> domainEvent, CancellationToken cancellationToken = default)
        {
            var bank = domainEvent.Entity;

            var opening = bank.Openings.FirstOrDefault(x => x.IsFeedFromClosingOperation == false);

            var command = new CreateBankTransactionHistoryCommand(bank.Id, opening.OpeningDate, "موجودی اولیه",
                opening.OpeningBalance, 0, BankTransactionType.Opening, bank.Id, opening.FinancialPeriodId);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}