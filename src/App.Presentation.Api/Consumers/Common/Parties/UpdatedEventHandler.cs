using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.ApplicationServices.Common.BankAccountTransactionHistories.Commands;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.BankAccountTransactionHistories;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;

namespace App.Presentation.Api.Consumers.Common.Parties
{
    public class UpdatedEventHandler : IEntityUpdatedHandler<Party>
    {
        private readonly CommandPipeline commandPipeline;
        private readonly IBankAccountTransactionHistoryRepository bankAccountTransactionRepository;

        public UpdatedEventHandler(CommandPipeline commandPipeline,
            IBankAccountTransactionHistoryRepository bankAccountTransactionRepository)
        {
            this.commandPipeline = commandPipeline;
            this.bankAccountTransactionRepository = bankAccountTransactionRepository;
        }

        public async Task HandleAsync(EntityUpdated<Party> domainEvent, CancellationToken cancellationToken = default)
        {
            await UpdateDetailedAccount(domainEvent, cancellationToken);
        }

        private async Task UpdateDetailedAccount(EntityUpdated<Party> domainEvent, CancellationToken cancellationToken)
        {
            var party = domainEvent.Entity;

            var command = new UpdateDetailedAccountCommand(party.DetailedAccountId, party.Code, party.DisplayName, party.IsActive);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
