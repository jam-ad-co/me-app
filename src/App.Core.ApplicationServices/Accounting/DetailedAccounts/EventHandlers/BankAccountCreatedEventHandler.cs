using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

public class BankAccountCreatedEventHandler : IEntityCreatedHandler<BankAccount>
{
    private readonly CommandPipeline commandPipeline;

    public BankAccountCreatedEventHandler(CommandPipeline commandPipeline)
    {
        this.commandPipeline = commandPipeline;
    }

    public async Task HandleAsync(EntityCreated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
    {
        var bankAccount = domainEvent.Entity;

        var command = new CreateDetailedAccountCommand(bankAccount.DetailedAccountId, bankAccount.Code, bankAccount.Title,
            DetailedAccountType.BankAccount, bankAccount.IsActive, bankAccount.Id);

        await commandPipeline.SendAsync(command, cancellationToken);
    }
}
