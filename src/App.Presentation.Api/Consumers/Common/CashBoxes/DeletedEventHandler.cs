using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.CashBoxes;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.CashBoxes
{
    public class DeletedEventHandler : IEntityDeletedHandler<CashBox>
    {
        private readonly CommandPipeline commandPipeline;

        public DeletedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityDeleted<CashBox> domainEvent, CancellationToken cancellationToken = default)
        {
            await DeleteDetailedAccount(domainEvent, cancellationToken);
        }

        private async Task DeleteDetailedAccount(EntityDeleted<CashBox> domainEvent, CancellationToken cancellationToken)
        {
            var cashBox = domainEvent.Entity;

            var command = new DeleteDetailedAccountCommand(cashBox.DetailedAccountId);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
