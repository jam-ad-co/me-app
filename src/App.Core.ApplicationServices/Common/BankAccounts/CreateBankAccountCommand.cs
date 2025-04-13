using App.Core.Domain.Common.BankAccounts;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankAccounts
{
    public class CreateBankAccountCommand : ICommand<short>
    {
        public CreateBankAccountCommand(string code, string title, string bankName, string branchName,
            string branchCode, string type, string accountNumber, string cardNumber, string iban,
            string ownerName, bool isActive)
        {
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
        }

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
    }

    public class CreateBankAccountCommandHandler : CommandHandler<CreateBankAccountCommand, short>
    {
        private readonly IBankAccountsRepository bankAccountsRepository;

        public CreateBankAccountCommandHandler(IBankAccountsRepository bankAccountsRepository)
        {
            this.bankAccountsRepository = bankAccountsRepository;
        }

        public override async Task<short> HandleAsync(CreateBankAccountCommand command,
            CancellationToken cancellationToken = default)
        {
            var codeExists = await bankAccountsRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(BankAccountExceptions.BankAccountCodeConflictException);

            var id = await bankAccountsRepository.GenerateNextIdAsync(cancellationToken);
            var bankAccount = new BankAccount(id, command.Code, command.Title, command.BankName,
                command.BranchName, command.BranchCode, command.Type, command.AccountNumber,
                command.CardNumber, command.Iban, command.OwnerName, command.IsActive);

            await bankAccountsRepository.AddAsync(bankAccount, cancellationToken);

            return id;
        }
    }
}
