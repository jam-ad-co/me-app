using App.Core.Domain.Common.Nodes;
using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Poses.Commands
{
    public class CreatePosCommand : ICommand<int>
    {
        public CreatePosCommand(string code, string title, string terminalNumber, bool isActive, int bankAccountId)
        {
            Code = code;
            Title = title;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankAccountId = bankAccountId;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public string TerminalNumber { get; set; }
        public bool IsActive { get; set; }
        public int BankAccountId { get; set; }
    }

    public class CreatePosCommandHandler : ApplicationCommandHandler<CreatePosCommand, int>
    {
        private readonly IPosesRepository posesRepository;
        private readonly INodesRepository nodesRepository;

        public CreatePosCommandHandler(IPosesRepository posesRepository,
            INodesRepository nodesRepository)
        {
            this.posesRepository = posesRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task<int> HandleAsync(CreatePosCommand command, CancellationToken cancellationToken = default)
        {
            var codeIsDuplicate = await posesRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeIsDuplicate.IfTrue().Throw(PosExceptions.PosCodeConflictException);

            var titleIsDuplicate = await posesRepository.TerminalNumberExistsAsync(command.TerminalNumber, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(PosExceptions.PosTitleConflictException);

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = await posesRepository.GenerateNextCodeAsync(0, cancellationToken);

            var id = await nodesRepository.GenerateNextIdAsync(cancellationToken);

            var node = new Node(id, command.Code, command.Title, NodeType.Pos, command.IsActive);
            var pos = new Pos(id, command.Code, command.Title, command.TerminalNumber, command.IsActive, command.BankAccountId, FiscalPeriodId);

            await nodesRepository.AddAsync(node, cancellationToken);
            await posesRepository.AddAsync(pos, cancellationToken);

            return id;
        }
    }
}
