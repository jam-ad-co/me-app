using App.Core.Domain.BankAccounts;
using App.Core.Domain.BankAccounts.Contracts;
using App.Core.Domain.BankAccounts.Entities;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.BankAccounts.Commands
{
    public class CreateBankAccountCommand : ICommand<long>
    {
        public CreateBankAccountCommand(string code, string title, long bankId, string branchName, string branchCode, string type, string number, string cardNumber, string iban, string ownerName, bool isActive)
        {
            Code = code;
            Title = title;
            BankId = bankId;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            Number = number;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public long BankId { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string Type { get; set; }
        public string Number { get; set; }
        public string CardNumber { get; set; }
        public string Iban { get; set; }
        public string OwnerName { get; set; }
        public bool IsActive { get; set; }

    }

    public class CreateBankAccountCommandHandler : CommandHandler<CreateBankAccountCommand, long>
    {
        private readonly IBankAccountsRespository bankAccountsRespository;

        public CreateBankAccountCommandHandler(IBankAccountsRespository bankAccountsRespository)
        {
            this.bankAccountsRespository = bankAccountsRespository;
        }

        public override async Task<long> HandleAsync(CreateBankAccountCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await bankAccountsRespository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(Exceptions.BankAccountCodeConflictException);

            var id = await bankAccountsRespository.GenerateNextIdAsync(cancellationToken);
            var bankAccount = new BankAccount(id, command.Code, command.Title, command.BankId, command.BranchName, command.BranchCode, command.Type, command.Number, command.CardNumber, command.Iban, command.OwnerName, command.IsActive);

            await bankAccountsRespository.AddAsync(bankAccount, cancellationToken);
            return id;
        }
    }
}
