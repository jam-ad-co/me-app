using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Poses.Commands
{
    public class CreatePosCommand : ICommand<int>
    {
        public CreatePosCommand(string code, string terminalNumber, bool isActive, int bankAccountId)
        {
            Code = code;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankAccountId = bankAccountId;
        }

        public string Code { get; set; }
        public string TerminalNumber { get; set; }
        public bool IsActive { get; set; }
        public int BankAccountId { get; set; }
    }

    public class CreatePosCommandHandler : ApplicationCommandHandler<CreatePosCommand, int>
    {
        private readonly IPosesRepository posesRepository;

        public CreatePosCommandHandler(IPosesRepository posesRepository)
        {
            this.posesRepository = posesRepository;
        }

        public override async Task<int> HandleAsync(CreatePosCommand command, CancellationToken cancellationToken = default)
        {
            var codeIsDuplicate = await posesRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeIsDuplicate.IfTrue().Throw(PosExceptions.PosCodeConflictException);

            var titleIsDuplicate = await posesRepository.TerminalNumberExistsAsync(command.TerminalNumber, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(PosExceptions.PosTitleConflictException);

            var id = await posesRepository.GenerateNextIdAsync(cancellationToken);

            var pos = new Pos(id, command.Code, command.TerminalNumber, command.IsActive, command.BankAccountId);

            await posesRepository.AddAsync(pos, cancellationToken);

            return id;
        }
    }
}
