using App.Core.Domain.Common.BankAccounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankAccounts.Commands
{
    public class UpdateBankAccountCommand : ICommand
    {
        public UpdateBankAccountCommand(short id, string code, string title, string bankName,
            string branchName, string branchCode, string type, string accountNumber, string cardNumber,
            string iban, string ownerName, bool isActive, decimal openingBalance, int version)
        {
            Id = id;
            Code = code;
            Title = title;
            BankName = bankName;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            AccountNumber = accountNumber;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;
            OpeningBalance = openingBalance;
            Version = version;
        }

        public short Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string Type { get; set; }
        public string AccountNumber { get; set; }
        public string CardNumber { get; set; }
        public string Iban { get; set; }
        public string OwnerName { get; set; }
        public bool IsActive { get; set; }
        public decimal OpeningBalance { get; set; }
        public int Version { get; set; }
    }

    public class UpdateBankAccountCommandHandler : CommandHandler<UpdateBankAccountCommand>
    {
        private readonly IBankAccountsRepository bankAccountsRepository;

        public UpdateBankAccountCommandHandler(IBankAccountsRepository bankAccountsRepository)
        {
            this.bankAccountsRepository = bankAccountsRepository;
        }

        public override async Task HandleAsync(UpdateBankAccountCommand command,
            CancellationToken cancellationToken = default)
        {
            var bankAccount = await bankAccountsRepository.GetAsync(command.Id, cancellationToken);
            bankAccount.IfNull().Throw<NotFoundException>();

            bankAccount.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (command.Code != bankAccount.Code) 
            {
                var codeExists = await bankAccountsRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeExists.IfTrue().Throw(BankAccountExceptions.BankAccountCodeConflictException);
            }

            bankAccount.Update(command.Code, command.Title, command.BankName, command.BranchName,
                command.BranchCode, command.Type, command.AccountNumber, command.CardNumber,
                command.Iban, command.OwnerName, command.IsActive, command.OpeningBalance);

            await bankAccountsRepository.UpdateAsync(bankAccount);
        }
    }
}
