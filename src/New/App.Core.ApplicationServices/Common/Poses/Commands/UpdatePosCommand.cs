using App.Core.Domain.Common.Nodes;
using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Poses.Commands
{
    public class UpdatePosCommand : ICommand
    {
        public UpdatePosCommand(int id, string code, string title, string terminalNumber, bool isActive, int bankAccountId, int? version)
        {
            Id = id;
            Code = code;
            Title = title;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankAccountId = bankAccountId;
            Version = version;
        }

        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string TerminalNumber { get; set; }
        public bool IsActive { get; set; }
        public int BankAccountId { get; set; }
        public int? Version { get; set; }
    }

    public class UpdatePosCommandHandler : ApplicationCommandHandler<UpdatePosCommand>
    {
        private readonly IPosesRepository posesRepository;
        private readonly INodesRepository nodesRepository;

        public UpdatePosCommandHandler(IPosesRepository posesRepository,
            INodesRepository nodesRepository)
        {
            this.posesRepository = posesRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task HandleAsync(UpdatePosCommand command, CancellationToken cancellationToken = default)
        {
            var node = await nodesRepository.GetByIdAsync(command.Id, cancellationToken);
            var pos = await posesRepository.GetByIdAsync(command.Id, cancellationToken);

            (node is null || pos is null).IfTrue().Throw<NotFoundException>();

            pos.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = pos.Code;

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

            node.Update(command.Code, command.Title, command.IsActive);
            pos.Update(command.Code, command.Title, command.TerminalNumber, command.IsActive, command.BankAccountId);

            await posesRepository.UpdateAsync(pos, cancellationToken);
        }
    }
}
