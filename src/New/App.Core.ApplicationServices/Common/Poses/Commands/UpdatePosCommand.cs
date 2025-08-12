using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Poses.Commands
{
    public class UpdatePosCommand : ICommand
    {
        public UpdatePosCommand(int id, string code, string terminalNumber, bool isActive, int bankAccountId, int version)
        {
            Id = id;
            Code = code;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankAccountId = bankAccountId;
            Version = version;
        }

        public int Id { get; set; }
        public string Code { get; set; }
        public string TerminalNumber { get; set; }
        public bool IsActive { get; set; }
        public int BankAccountId { get; set; }
        public int Version { get; set; }
    }

    public class UpdatePosCommandHandler : ApplicationCommandHandler<UpdatePosCommand>
    {
        private readonly IPosesRepository posesRepository;

        public UpdatePosCommandHandler(IPosesRepository posesRepository)
        {
            this.posesRepository = posesRepository;
        }

        public override async Task HandleAsync(UpdatePosCommand command, CancellationToken cancellationToken = default)
        {
            var pos = await posesRepository.GetAsync(command.Id, cancellationToken);
            pos.IfNull().Throw<NotFoundException>();

            pos.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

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

            await posesRepository.UpdateAsync(pos, cancellationToken);
        }
    }
}
