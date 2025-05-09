using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.CostCenters;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.CostCenters
{
    public class UpdatedEventHandler : IEntityUpdatedHandler<CostCenter>
    {
        private readonly CommandPipeline commandPipeline;

        public UpdatedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityUpdated<CostCenter> domainEvent, CancellationToken cancellationToken = default)
        {
            await UpdateDetailedAccount(domainEvent, cancellationToken);
        }

        private async Task UpdateDetailedAccount(EntityUpdated<CostCenter> domainEvent, CancellationToken cancellationToken)
        {
            var costCenter = domainEvent.Entity;

            var command = new UpdateDetailedAccountCommand(costCenter.DetailedAccountId, costCenter.Code, costCenter.Title, costCenter.IsActive);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
