using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

public class BankAccountDeletedEventHandler : IEntityDeletedHandler<BankAccount>
{
    private readonly CommandPipeline commandPipeline;

    public BankAccountDeletedEventHandler(CommandPipeline commandPipeline)
    {
        this.commandPipeline = commandPipeline;
    }

    public async Task HandleAsync(EntityDeleted<BankAccount> domainEvent, CancellationToken cancellationToken = default)
    {
        var bankAccount = domainEvent.Entity;

        var command = new DeleteDetailedAccountCommand(bankAccount.DetailedAccountId);

        await commandPipeline.SendAsync(command, cancellationToken);
    }
}