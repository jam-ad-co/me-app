using App.Core.Domain.BankAccounts.Entities;
using App.Core.Domain.Events;
using Microsoft.Extensions.Logging;

namespace App.Core.ApplicationServices.Accounting.SubsidiaryLedgers
{
    public class BankAccountCreatedEventHandler : IEntityCreatedHandler<BankAccount>
    {
        private readonly ILogger<BankAccountCreatedEventHandler> logger;

        public BankAccountCreatedEventHandler(ILogger<BankAccountCreatedEventHandler> logger)
        {
            this.logger = logger;
        }

        public Task HandleAsync(EntityCreated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("***** EVENT **** {@entity}", domainEvent.Entity);
            return Task.CompletedTask;
        }
    }
}
