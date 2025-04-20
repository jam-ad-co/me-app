using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
using App.Core.ApplicationServices.Common.BankAccountTransactionHistories.Commands;
using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.BankAccountTransactionHistories;
using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;

public class CreatedEventHandler : IEntityCreatedHandler<BankAccount>
{
    private readonly CommandPipeline commandPipeline;
    private readonly IFinancialPeriodsRepository financialPeriodsRepository;
    private readonly ApplicationRequestContext applicationRequestContext;

    public CreatedEventHandler(CommandPipeline commandPipeline,
        IFinancialPeriodsRepository financialPeriodsRepository,
        ApplicationRequestContext applicationRequestContext)
    {
        this.commandPipeline = commandPipeline;
        this.financialPeriodsRepository = financialPeriodsRepository;
        this.applicationRequestContext = applicationRequestContext;
    }

    public async Task HandleAsync(EntityCreated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
    {
        await CreateDetailedAccountCommand(domainEvent, cancellationToken);
        await CreateBankAccountTransaction(domainEvent, cancellationToken);
    }

    private async Task CreateDetailedAccountCommand(EntityCreated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
    {
        var bankAccount = domainEvent.Entity;

        var command = new CreateDetailedAccountCommand(bankAccount.DetailedAccountId, bankAccount.Code, bankAccount.Title,
        DetailedAccountType.BankAccount, bankAccount.IsActive, bankAccount.Id);

        await commandPipeline.SendAsync(command, cancellationToken);
    }

    private async Task CreateBankAccountTransaction(EntityCreated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
    {
        var bankAccount = domainEvent.Entity;

        var financialPeriod = await financialPeriodsRepository.GetAsync(applicationRequestContext.FinancialPeriodId, cancellationToken);

        var command = new CreateBankAccountTransactionHistoryCommand(bankAccount.Id, financialPeriod.FromDate, "موجودی اولیه",
            bankAccount.OpeningBalance, 0, BankAccountTransactionHistoryType.Opening, bankAccount.Id, financialPeriod.Id);

        await commandPipeline.SendAsync(command, cancellationToken);
    }
}
