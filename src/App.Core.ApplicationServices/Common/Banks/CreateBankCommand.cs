using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.Banks;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.Banks
{
    public class CreateBankCommand : ICommand<short>
    {
        public CreateBankCommand(
            string code, string title, string bankName, string branchName, string branchCode,
            string type, string accountNumber, string cardNumber, string iban,
            string ownerName, bool isActive, decimal openingBalance, DateOnly openingDate)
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
            OpeningBalance = openingBalance;
            OpeningDate = openingDate;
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
        public decimal OpeningBalance { get; set; }
        public DateOnly OpeningDate { get; set; }
    }

    public class CreateBankCommandHandler : ApplicationCommandHandler<CreateBankCommand, short>
    {
        private readonly IBanksRepository banksRepository;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public CreateBankCommandHandler(IBanksRepository banksRepository, IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.banksRepository = banksRepository;
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public override async Task<short> HandleAsync(CreateBankCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await banksRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(BankExceptions.BankCodeConflictException());

            var titleExists = await banksRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleExists.IfTrue().Throw(BankExceptions.BankTitleConflictException());

            var id = await banksRepository.GenerateNextIdAsync(cancellationToken);
            var detailedAccountId = await detailedAccountsRepository.GenerateNextIdAsync(cancellationToken);
            id = (short)detailedAccountId;

            var bank = new Bank(id, command.Code, command.Title, command.BankName, command.BranchName,
                command.BranchCode, command.Type, command.AccountNumber, command.CardNumber,
                command.Iban, command.OwnerName, command.IsActive, detailedAccountId, 
                FinancialPeriodId, command.OpeningBalance, command.OpeningDate);

            await banksRepository.AddAsync(bank, cancellationToken);

            return id;
        }
    }

}
