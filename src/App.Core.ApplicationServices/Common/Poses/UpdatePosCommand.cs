using App.Core.ApplicationsServices;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.Poses
{
    public class UpdatePosCommand : ICommand
    {
        public UpdatePosCommand(short id, string code, string terminalNumber, bool isActive, short bankAccountId, int version)
        {
            Id = id;
            Code = code;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankAccountId = bankAccountId;
            Version = version;
        }

        public short Id { get; set; }
        public string Code { get; set; }
        public string TerminalNumber { get; set; }
        public bool IsActive { get; set; }
        public short BankAccountId { get; set; }
        public int Version { get; set; }
    }

    public class UpdatePosCommandHandler : ApplicationCommandHandler<UpdatePosCommand>
    {
        private readonly IPosesRepository posesRepository;
        private readonly IBankAccountsRepository banksRepository;

        public UpdatePosCommandHandler(IPosesRepository posesRepository,
            IBankAccountsRepository banksRepository)
        {
            this.posesRepository = posesRepository;
            this.banksRepository = banksRepository;
        }

        public override async Task HandleAsync(UpdatePosCommand command, CancellationToken cancellationToken = default)
        {
            var pos = await posesRepository.GetAsync(command.Id, cancellationToken);
            pos.IfNull().Throw<NotFoundException>();

            pos.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (command.BankAccountId != pos.BankAccountId) 
            {
                var bank = await banksRepository.GetAsync(command.BankAccountId, cancellationToken);
                bank.IfNull().Throw(BankAccountExceptions.InvalidBankException);
            }

            if (command.Code != pos.Code) 
            {
                var codeIsDuplicate = await posesRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeIsDuplicate.IfTrue().Throw(PosExceptions.PosCodeConflictException);
            }

            if (command.TerminalNumber != pos.TerminalNumber) 
            {
                var titleIsDuplicate = await posesRepository.TerminalNumberExistsAsync(command.TerminalNumber, cancellationToken);
                titleIsDuplicate.IfTrue().Throw(PosExceptions.PosTitleConflictException);            
            }

            pos.Update(command.Code, command.TerminalNumber, command.IsActive, command.BankAccountId);
        }
    }
}
