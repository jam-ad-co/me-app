using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.CostCenters;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.CostCenters
{
    public class DeletedEventHandler : IEntityDeletedHandler<CostCenter>
    {
        private readonly CommandPipeline commandPipeline;

        public DeletedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityDeleted<CostCenter> domainEvent, CancellationToken cancellationToken = default)
        {
            await DeleteDetailedAccount(domainEvent, cancellationToken);
        }

        private async Task DeleteDetailedAccount(EntityDeleted<CostCenter> domainEvent, CancellationToken cancellationToken)
        {
            var costCenter = domainEvent.Entity;

            var command = new DeleteDetailedAccountCommand(costCenter.DetailedAccountId);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
