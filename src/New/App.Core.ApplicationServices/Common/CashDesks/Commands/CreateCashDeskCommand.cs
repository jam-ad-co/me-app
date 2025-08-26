using App.Core.Domain.Common.CashDesks;
using App.Core.Domain.Common.Nodes;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.CashDesks.Commands
{
    public class CreateCashDeskCommand : ICommand<int>
    {
        public CreateCashDeskCommand(string code, string title, bool isActive, decimal openingBalance)
        {
            Code = code;
            Title = title;
            IsActive = isActive;
            OpeningBalance = openingBalance;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public decimal OpeningBalance { get; set; }
    }

    public class CreateCashDeskCommandHandler : ApplicationCommandHandler<CreateCashDeskCommand, int>
    {
        private readonly ICashDesksRepository cashDesksRepository;
        private readonly INodesRepository nodesRepository;

        public CreateCashDeskCommandHandler(ICashDesksRepository cashDesksRepository, 
            INodesRepository nodesRepository)
        {
            this.cashDesksRepository = cashDesksRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task<int> HandleAsync(CreateCashDeskCommand command, CancellationToken cancellationToken = default)
        {
            var codeIsDuplicate = await cashDesksRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeIsDuplicate.IfTrue().Throw(CashDeskExceptions.CashBoxCodeConflictException);

            var titleIsDuplicate = await cashDesksRepository.TitleExistsAsync(command.Code, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(CashDeskExceptions.CashBoxTitleConflictException);

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = await cashDesksRepository.GenerateNextCodeAsync(0, cancellationToken);

            var id = await nodesRepository.GenerateNextIdAsync(cancellationToken);

            var node = new Node(id, command.Code, command.Title, NodeType.CashDesk, command.IsActive);
            var cashDesk = new CashDesk(id, command.Code, command.Title, command.IsActive, FiscalPeriodId, command.OpeningBalance);

            await nodesRepository.AddAsync(node, cancellationToken);
            await cashDesksRepository.AddAsync(cashDesk, cancellationToken);

            return id;
        }
    }
}
