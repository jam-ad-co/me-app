using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.ApplicationServices.Common.BankAccountTransactionHistories.Commands;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.BankAccountTransactionHistories;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

public class UpdatedEventHandler : IEntityUpdatedHandler<BankAccount>
{
    private readonly CommandPipeline commandPipeline;
    private readonly IBankAccountTransactionHistoryRepository bankAccountTransactionRepository;

    public UpdatedEventHandler(CommandPipeline commandPipeline,
        IBankAccountTransactionHistoryRepository bankAccountTransactionRepository)
    {
        this.commandPipeline = commandPipeline;
        this.bankAccountTransactionRepository = bankAccountTransactionRepository;
    }

    public async Task HandleAsync(EntityUpdated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
    {
        await UpdateDetailedAccount(domainEvent, cancellationToken);
        await UpdateBankAccountTransaction(domainEvent, cancellationToken);
    }

    private async Task UpdateDetailedAccount(EntityUpdated<BankAccount> domainEvent, CancellationToken cancellationToken)
    {
        var bankAccount = domainEvent.Entity;

        var command = new UpdateDetailedAccountCommand(bankAccount.DetailedAccountId, bankAccount.Code, bankAccount.Title, bankAccount.IsActive);

        await commandPipeline.SendAsync(command, cancellationToken);
    }

    private async Task UpdateBankAccountTransaction(EntityUpdated<BankAccount> domainEvent, CancellationToken cancellationToken)
    {
        var bankAccount = domainEvent.Entity;

        var bankAccountTransaction = await bankAccountTransactionRepository.GetByReferenceAsync(BankAccountTransactionHistoryType.Opening, bankAccount.Id, cancellationToken);
        bankAccountTransaction.IfNull().Throw<NotFoundException>();

        var command = new UpdateBankAccountTransactionHistoryCommand(bankAccountTransaction.Id, bankAccount.Id,
            bankAccountTransaction.Date, bankAccountTransaction.Description, bankAccount.OpeningBalance, 0);

        await commandPipeline.SendAsync(command, cancellationToken);
    }
}
