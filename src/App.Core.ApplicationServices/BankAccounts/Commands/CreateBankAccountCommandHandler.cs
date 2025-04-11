using App.Core.Domain.BankAccounts;
using App.Core.Domain.BankAccounts.Contracts;
using App.Core.Domain.BankAccounts.Entities;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.BankAccounts.Commands
{
    public class CreateBankAccountCommandHandler : CommandHandler<CreateBankAccountCommand, string>
    {
        private readonly IBankAccountsRespository bankAccountsRespository;

        public CreateBankAccountCommandHandler(IBankAccountsRespository bankAccountsRespository)
        {
            this.bankAccountsRespository = bankAccountsRespository;
        }

        public override async Task<string> HandleAsync(CreateBankAccountCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await bankAccountsRespository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(Exceptions.BankAccountCodeConflictException);

            var id = await bankAccountsRespository.GenerateNextIdAsync(cancellationToken);
            var bankAccount = new BankAccount(id, command.Code, command.Title, command.BankName, command.BranchName, command.BranchCode, command.Type, command.AccountNumber, command.CardNumber, command.Iban, command.OwnerName, command.IsActive);

            await bankAccountsRespository.AddAsync(bankAccount, cancellationToken);
            return id;
        }
    }
}
