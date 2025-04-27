using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.Banks;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.Banks
{
    public class DeletedEventHandler : IEntityDeletedHandler<Bank>
    {
        private readonly CommandPipeline commandPipeline;

        public DeletedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityDeleted<Bank> domainEvent, CancellationToken cancellationToken = default)
        {
            await DeleteDetailedAccount(domainEvent, cancellationToken);
        }

        private async Task DeleteDetailedAccount(EntityDeleted<Bank> domainEvent, CancellationToken cancellationToken)
        {
            var bank = domainEvent.Entity;

            var command = new DeleteDetailedAccountCommand(bank.DetailedAccountId);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}