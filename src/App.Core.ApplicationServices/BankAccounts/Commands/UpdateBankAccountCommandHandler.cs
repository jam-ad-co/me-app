using App.Core.Domain.Accounting.DetailedAccounts.Entites;
using App.Core.Domain.BankAccounts;
using App.Core.Domain.BankAccounts.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.BankAccounts.Commands
{
    public class UpdateBankAccountCommandHandler : CommandHandler<UpdateBankAccountCommand>
    {
        private readonly IBankAccountsRespository bankAccountsRespository;

        public UpdateBankAccountCommandHandler(IBankAccountsRespository bankAccountsRespository)
        {
            this.bankAccountsRespository = bankAccountsRespository;
        }

        public override async Task HandleAsync(UpdateBankAccountCommand command, CancellationToken cancellationToken = default)
        {
            var bankAccount = await bankAccountsRespository.GetAsync(command.Id, cancellationToken);
            bankAccount.IfNull().Throw<NotFoundException>();
            bankAccount.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            var codeExists = await bankAccountsRespository.CodeExistsAsync(command.Id, command.Code, cancellationToken);
            codeExists.IfTrue().Throw(Exceptions.BankAccountCodeConflictException);

            bankAccount.Update(command.Code, command.Title, command.BankName, command.BankName, command.BranchCode, command.Type, command.AccountNumber, command.CardNumber, command.Iban, command.OwnerName, command.IsActive);

            await bankAccountsRespository.UpdateAsync(bankAccount, cancellationToken);
        }
    }
}
