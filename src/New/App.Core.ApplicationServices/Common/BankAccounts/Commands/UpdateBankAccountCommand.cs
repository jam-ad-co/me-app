using App.Core.Domain.Common.BankAccounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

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
        private readonly IBankAccountRepository bankAccountRepository;

        public UpdateBankAccountCommandHandler(IBankAccountRepository bankAccountRepository)
        {
            this.bankAccountRepository = bankAccountRepository;
        }

        public override async Task HandleAsync(UpdateBankAccountCommand command, CancellationToken cancellationToken = default)
        {
            var bankAccount = await bankAccountRepository.FindOrThrowAsync(command.Id, cancellationToken);

            bankAccount.EnsureVersionUnchanged(command.Version);
            
            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = bankAccount.Code;
            else if(bankAccount.CodeChanged(command.Code))
                await bankAccountRepository.EnsureCodeIsUniqueAsync(command.Code, cancellationToken);

            if(bankAccount.TitleChanged(command.Title))
                await bankAccountRepository.EnsureTitleIsUniqueAsync(command.Title, cancellationToken); 

            bankAccount.Update(command.Code, command.Title, command.BankId, command.BranchName,
                command.BranchCode, command.Type, command.AccountNumber, command.CardNumber,
                command.Iban, command.OwnerName, command.IsActive);
        }
    }
}
