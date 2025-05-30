using App.Core.ApplicationServices.Common.TransactionHistories.Commands;
using App.Core.Domain.Events;
using App.Core.Domain.Treasury.Receipts;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Treasury.Receipts
{
    public class UpdatedEventHandlers : IEntityUpdatedHandler<Receipt>
    {
        private readonly CommandPipeline commandPipeline;

        public UpdatedEventHandlers(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityUpdated<Receipt> domainEvent, CancellationToken cancellationToken = default)
        {
            var command = new AddOrUpdateReceiptTransactionHistoriesCommand(domainEvent.Entity);
            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}