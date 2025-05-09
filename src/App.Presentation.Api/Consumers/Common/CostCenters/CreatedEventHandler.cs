using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.CostCenters;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.CostCenters
{
    public class CreatedEventHandler : IEntityCreatedHandler<CostCenter>
    {
        private readonly CommandPipeline commandPipeline;
        private readonly ApplicationRequestContext applicationRequestContext;

        public CreatedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityCreated<CostCenter> domainEvent, CancellationToken cancellationToken = default)
        {
            await CreateDetailedAccountCommand(domainEvent, cancellationToken);
        }

        private async Task CreateDetailedAccountCommand(EntityCreated<CostCenter> domainEvent, CancellationToken cancellationToken = default)
        {
            var costCenter = domainEvent.Entity;

            var command = new CreateDetailedAccountCommand(costCenter.DetailedAccountId, costCenter.Code, costCenter.Title,
                DetailedAccountType.CostCenter, costCenter.IsActive, costCenter.Id);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
