using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.Poses;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.Poses
{
    public class DeletedEventHandler : IEntityDeletedHandler<Pos>
    {
        private readonly CommandPipeline commandPipeline;

        public DeletedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityDeleted<Pos> domainEvent, CancellationToken cancellationToken = default)
        {
            await DeleteDetailedAccount(domainEvent, cancellationToken);
        }

        private async Task DeleteDetailedAccount(EntityDeleted<Pos> domainEvent, CancellationToken cancellationToken)
        {
            var pos = domainEvent.Entity;

            var command = new DeleteDetailedAccountCommand(pos.DetailedAccountId);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
