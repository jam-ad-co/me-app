using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.DetailAccounts;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.BankAccounts.Commands
{
    public class CreateBankAccountCommand : ICommand<int>
    {
        public CreateBankAccountCommand(string code, string title, short bankId, string branchName, string branchCode, string type,
            string accountNumber, string cardNumber, string iban, string ownerName, bool isActive, decimal openingBalance)
        {
            Code = code;
            Title = title;
            BankId = bankId;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            AccountNumber = accountNumber;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;
            OpeningBalance = openingBalance;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public short BankId { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string Type { get; set; }
        public string AccountNumber { get; set; }
        public string CardNumber { get; set; }
        public string Iban { get; set; }
        public string OwnerName { get; set; }
        public bool IsActive { get; set; }
        public decimal OpeningBalance { get; set; }
    }

    public class CreateBankAccountCommandHandler : ApplicationCommandHandler<CreateBankAccountCommand, int>
    {
        private readonly IBankAccountRepository bankAccountRepository;
        private readonly IDetailAccountRepository detailAccountRepository;

        public CreateBankAccountCommandHandler(IBankAccountRepository bankAccountRepository,
            IDetailAccountRepository detailAccountRepository)
        {
            this.bankAccountRepository = bankAccountRepository;
            this.detailAccountRepository = detailAccountRepository;
        }

        public override async Task<int> HandleAsync(CreateBankAccountCommand command, CancellationToken cancellationToken = default)
        {
            if(string.IsNullOrWhiteSpace(command.Code))
                command.Code = await bankAccountRepository.GenerateNextCodeAsync(0, cancellationToken);
            else
                await bankAccountRepository.EnsureCodeIsUniqueAsync(command.Code, cancellationToken);

            await bankAccountRepository.EnsureTitleIsUniqueAsync(command.Title, cancellationToken); 

            var id = await detailAccountRepository.GenerateNextIdAsync(cancellationToken);
            var bankAccount = new BankAccount(id, command.Code, command.Title, command.BankId, command.BranchName, command.BranchCode, 
                command.Type, command.AccountNumber, command.CardNumber, command.Iban, command.OwnerName, command.IsActive, 
                FiscalPeriodId, command.OpeningBalance);

            await bankAccountRepository.AddAsync(bankAccount, cancellationToken);

            return id;
        }
    }
}
