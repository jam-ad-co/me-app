using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

public class BankAccountUpdatedEventHandler : IEntityUpdatedHandler<BankAccount>
{
    private readonly CommandPipeline commandPipeline;

    public BankAccountUpdatedEventHandler(CommandPipeline commandPipeline)
    {
        this.commandPipeline = commandPipeline;
    }

    public async Task HandleAsync(EntityUpdated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
    {
        var bankAccount = domainEvent.Entity;

        var command = new UpdateDetailedAccountCommand(bankAccount.DetailedAccountId, bankAccount.Code, bankAccount.Title, bankAccount.IsActive);

        await commandPipeline.SendAsync(command, cancellationToken);
    }
}
