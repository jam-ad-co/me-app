using App.Core.Domain.Common.Banks;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.Banks
{
    public class UpdateBankCommand : ICommand
    {
        public UpdateBankCommand(
            short id, string code, string title, string bankName, string branchName, string branchCode,
            string type, string accountNumber, string cardNumber, string iban,
            string ownerName, bool isActive, int version)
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
        public int Version { get; set; }
    }

    public class UpdateBankCommandHandler : CommandHandler<UpdateBankCommand>
    {
        private readonly IBanksRepository banksRepository;

        public UpdateBankCommandHandler(IBanksRepository banksRepository)
        {
            this.banksRepository = banksRepository;
        }

        public override async Task HandleAsync(UpdateBankCommand command, CancellationToken cancellationToken = default)
        {
            var bank = await banksRepository.GetAsync(command.Id, cancellationToken);
            bank.IfNull().Throw<NotFoundException>();

            bank.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (command.Code != bank.Code) 
            {
                var codeExists = await banksRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeExists.IfTrue().Throw(BankExceptions.BankCodeConflictException());
            }

            if (command.Title != bank.Title) 
            {
                var titleExists = await banksRepository.TitleExistsAsync(command.Title, cancellationToken);
                titleExists.IfTrue().Throw(BankExceptions.BankTitleConflictException());
            }

            bank.Update(command.Code, command.Title, command.BankName, command.BranchName,
                command.BranchCode, command.Type, command.AccountNumber, command.CardNumber,
                command.Iban, command.OwnerName, command.IsActive);
        }
    }
}
