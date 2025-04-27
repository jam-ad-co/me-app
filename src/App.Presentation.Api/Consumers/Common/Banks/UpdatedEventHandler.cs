using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.Banks;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Common.Banks
{
    public class UpdatedEventHandler : IEntityUpdatedHandler<Bank>
    {
        private readonly CommandPipeline commandPipeline;

        public UpdatedEventHandler(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        public async Task HandleAsync(EntityUpdated<Bank> domainEvent, CancellationToken cancellationToken = default)
        {
            await UpdateDetailedAccount(domainEvent, cancellationToken);
        }

        private async Task UpdateDetailedAccount(EntityUpdated<Bank> domainEvent, CancellationToken cancellationToken)
        {
            var bank = domainEvent.Entity;

            var command = new UpdateDetailedAccountCommand(bank.DetailedAccountId, bank.Code, bank.Title, bank.IsActive);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}