using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.Poses;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.Poses
{
    public class CreatedEventHandler : IEntityCreatedHandler<Pos>
    {
        private readonly CommandPipeline commandPipeline;
        private readonly ApplicationRequestContext applicationRequestContext;

        public CreatedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityCreated<Pos> domainEvent, CancellationToken cancellationToken = default)
        {
            await CreateDetailedAccountCommand(domainEvent, cancellationToken);
        }

        private async Task CreateDetailedAccountCommand(EntityCreated<Pos> domainEvent, CancellationToken cancellationToken = default)
        {
            var pos = domainEvent.Entity;

            var command = new CreateDetailedAccountCommand(pos.DetailedAccountId, pos.Code, pos.TerminalNumber,
                DetailedAccountType.Pos, pos.IsActive, pos.Id);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
