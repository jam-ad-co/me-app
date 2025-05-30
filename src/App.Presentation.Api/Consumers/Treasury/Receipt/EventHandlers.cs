using App.Core.ApplicationServices.Common.TransactionHistories.Commands;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Events;
using App.Core.Domain.Treasury.Receipts;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Treasury.Receipts
{
    public class EventHandlers : IEntityCreatedHandler<Receipt>,
        IEntityUpdatedHandler<Receipt>,
        IEntityDeletedHandler<Receipt>
    {
        private readonly CommandPipeline commandPipeline;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public EventHandlers(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityCreated<Receipt> domainEvent, CancellationToken cancellationToken = default)
        {
            var command = new AddOrUpdateReceiptTransactionHistoriesCommand(domainEvent.Entity);
            await commandPipeline.SendAsync(command, cancellationToken);
        }

        public async Task HandleAsync(EntityUpdated<Receipt> domainEvent, CancellationToken cancellationToken = default)
        {
            var command = new AddOrUpdateReceiptTransactionHistoriesCommand(domainEvent.Entity);
            await commandPipeline.SendAsync(command, cancellationToken);
        }

        public async Task HandleAsync(EntityDeleted<Receipt> domainEvent, CancellationToken cancellationToken = default)
        {
            var command = new DeleteReceiptTransactionHistoriesCommand(domainEvent.Entity);
            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}