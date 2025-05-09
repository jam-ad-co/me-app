using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.Poses;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.Poses
{
    public class UpdatedEventHandler : IEntityUpdatedHandler<Pos>
    {
        private readonly CommandPipeline commandPipeline;

        public UpdatedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityUpdated<Pos> domainEvent, CancellationToken cancellationToken = default)
        {
            await UpdateDetailedAccount(domainEvent, cancellationToken);
        }

        private async Task UpdateDetailedAccount(EntityUpdated<Pos> domainEvent, CancellationToken cancellationToken)
        {
            var pos = domainEvent.Entity;

            var command = new UpdateDetailedAccountCommand(pos.DetailedAccountId, pos.Code, pos.TerminalNumber, pos.IsActive);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
