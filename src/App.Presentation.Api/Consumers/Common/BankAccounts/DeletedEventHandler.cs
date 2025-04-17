using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

public class DeletedEventHandler : IEntityDeletedHandler<BankAccount>
{
    private readonly CommandPipeline commandPipeline;

    public DeletedEventHandler(CommandPipeline commandPipeline)
    {
        this.commandPipeline = commandPipeline;
    }

    public async Task HandleAsync(EntityDeleted<BankAccount> domainEvent, CancellationToken cancellationToken = default)
    {
        await DeleteDetailedAccount(domainEvent, cancellationToken);
    }

    private async Task DeleteDetailedAccount(EntityDeleted<BankAccount> domainEvent, CancellationToken cancellationToken)
    {
        var bankAccount = domainEvent.Entity;

        var command = new DeleteDetailedAccountCommand(bankAccount.DetailedAccountId);

        await commandPipeline.SendAsync(command, cancellationToken);
    }
}