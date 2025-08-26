using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Nodes;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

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
        private readonly IBankAccountsRepository bankAccountsRepository;
        private readonly INodesRepository nodesRepository;

        public CreateBankAccountCommandHandler(IBankAccountsRepository bankAccountsRepository,
            INodesRepository nodesRepository)
        {
            this.bankAccountsRepository = bankAccountsRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task<int> HandleAsync(CreateBankAccountCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await bankAccountsRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(BankAccountExceptions.BankAccountCodeConflictException());

            var titleExists = await bankAccountsRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleExists.IfTrue().Throw(BankAccountExceptions.BankAccountTitleConflictException());

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = await bankAccountsRepository.GenerateNextCodeAsync(0, cancellationToken);

            var id = await nodesRepository.GenerateNextIdAsync(cancellationToken);
            
            var node = new Node(id, command.Code, command.Title, NodeType.BankAccount, command.IsActive);

            var bankAccount = new BankAccount(id, command.Code, command.Title, command.BankId, command.BranchName, command.BranchCode, 
                command.Type, command.AccountNumber, command.CardNumber, command.Iban, command.OwnerName, command.IsActive, 
                FiscalPeriodId, command.OpeningBalance);

            await nodesRepository.AddAsync(node, cancellationToken);
            await bankAccountsRepository.AddAsync(bankAccount, cancellationToken);

            return id;
        }
    }
}
