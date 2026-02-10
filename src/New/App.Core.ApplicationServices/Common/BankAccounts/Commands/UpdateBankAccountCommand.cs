using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Nodes;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.BankAccounts.Commands
{
    public class UpdateBankAccountCommand : ICommand
    {
        public UpdateBankAccountCommand(int id, string code, string title, short bankId, string branchName, string branchCode, 
            string type, string accountNumber, string cardNumber, string iban, string ownerName, bool isActive, int? version)
        {
            Id = id;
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
            Version = version;
        }

        public int Id { get; set; }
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
        public int? Version { get; set; }
    }

    public class UpdateBankAccountCommandHandler : ApplicationCommandHandler<UpdateBankAccountCommand>
    {
        private readonly IBankAccountsRepository bankAccountsRepository;
        private readonly INodesRepository nodesRepository;

        public UpdateBankAccountCommandHandler(IBankAccountsRepository bankAccountsRepository,
            INodesRepository nodesRepository)
        {
            this.bankAccountsRepository = bankAccountsRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task HandleAsync(UpdateBankAccountCommand command, CancellationToken cancellationToken = default)
        {
            var node = await nodesRepository.GetByIdAsync(command.Id, cancellationToken);
            var bankAccount = await bankAccountsRepository.GetByIdAsync(command.Id, cancellationToken);

            (node is null || bankAccount is null).IfTrue().Throw<NotFoundException>();

            bankAccount.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = bankAccount.Code;

            if (command.Code != bankAccount.Code)
            {
                var codeExists = await bankAccountsRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeExists.IfTrue().Throw(BankAccountExceptions.BankAccountCodeConflictException());
            }

            if (command.Title != bankAccount.Title)
            {
                var titleExists = await bankAccountsRepository.TitleExistsAsync(command.Title, cancellationToken);
                titleExists.IfTrue().Throw(BankAccountExceptions.BankAccountTitleConflictException());
            }

            node.Update(command.Code, command.Title, command.IsActive);
            bankAccount.Update(command.Code, command.Title, command.BankId, command.BranchName,
                command.BranchCode, command.Type, command.AccountNumber, command.CardNumber,
                command.Iban, command.OwnerName, command.IsActive);

            await nodesRepository.UpdateAsync(node, cancellationToken);
            await bankAccountsRepository.UpdateAsync(bankAccount, cancellationToken);
        }
    }
}
