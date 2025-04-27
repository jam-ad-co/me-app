using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.Parties
{
    public class UpdatedEventHandler : IEntityUpdatedHandler<Party>
    {
        private readonly CommandPipeline commandPipeline;

        public UpdatedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityUpdated<Party> domainEvent, CancellationToken cancellationToken = default)
        {
            await UpdateDetailedAccount(domainEvent, cancellationToken);
        }

        private async Task UpdateDetailedAccount(EntityUpdated<Party> domainEvent, CancellationToken cancellationToken)
        {
            var party = domainEvent.Entity;

            var command = new UpdateDetailedAccountCommand(party.DetailedAccountId, party.Code, party.DisplayName, party.IsActive);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
