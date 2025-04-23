using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.CashBoxes;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.CashBoxes
{
    public class UpdatedEventHandler : IEntityUpdatedHandler<CashBox>
    {
        private readonly CommandPipeline commandPipeline;

        public UpdatedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityUpdated<CashBox> domainEvent, CancellationToken cancellationToken = default)
        {
            await UpdateDetailedAccount(domainEvent, cancellationToken);
        }

        private async Task UpdateDetailedAccount(EntityUpdated<CashBox> domainEvent, CancellationToken cancellationToken)
        {
            var cashBox = domainEvent.Entity;

            var command = new UpdateDetailedAccountCommand(cashBox.DetailedAccountId, cashBox.Code, cashBox.Title, cashBox.IsActive);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
