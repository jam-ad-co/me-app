
using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.Parties
{
    public class DeletedEventHandler : IEntityDeletedHandler<Party>
    {
        private readonly CommandPipeline commandPipeline;

        public DeletedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityDeleted<Party> domainEvent, CancellationToken cancellationToken = default)
        {
            await DeleteDetailedAccount(domainEvent, cancellationToken);
        }

        private async Task DeleteDetailedAccount(EntityDeleted<Party> domainEvent, CancellationToken cancellationToken)
        {
            var party = domainEvent.Entity;

            var command = new DeleteDetailedAccountCommand(party.DetailedAccountId);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
