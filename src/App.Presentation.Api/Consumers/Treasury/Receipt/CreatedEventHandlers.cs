using App.Core.ApplicationServices.Common.TransactionHistories.Commands;
using App.Core.Domain.Events;
using App.Core.Domain.Treasury.Receipts;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Treasury.Receipts
{
    public class CreatedEventHandlers : IEntityCreatedHandler<Receipt>
    {
        private readonly CommandPipeline commandPipeline;

        public CreatedEventHandlers(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityCreated<Receipt> domainEvent, CancellationToken cancellationToken = default)
        {
            var command = new AddOrUpdateReceiptTransactionHistoriesCommand(domainEvent.Entity);
            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}