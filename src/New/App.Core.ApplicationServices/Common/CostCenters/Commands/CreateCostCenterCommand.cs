using App.Core.Domain.Common.CostCenters;
using App.Core.Domain.Common.Nodes;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.CostCenters.Commands
{
    public class CreateCostCenterCommand : ICommand<int>
    {
        public CreateCostCenterCommand(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;
            IsActive = isActive;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCostCenterCommandHandler : ApplicationCommandHandler<CreateCostCenterCommand, int>
    {
        private readonly ICostCentersRepository costCentersRepository;
        private readonly INodesRepository nodesRepository;

        public CreateCostCenterCommandHandler(ICostCentersRepository costCentersRepository,
            INodesRepository nodesRepository)
        {
            this.costCentersRepository = costCentersRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task<int> HandleAsync(CreateCostCenterCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await costCentersRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(CostCenterExceptions.CodeConflictException());

            var titleExists = await costCentersRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleExists.IfTrue().Throw(CostCenterExceptions.TitleConflictException());

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = await costCentersRepository.GenerateNextCodeAsync(0, cancellationToken);

            var id = await nodesRepository.GenerateNextIdAsync(cancellationToken);

            var node = new Node(id, command.Code, command.Title, NodeType.CostCenter, command.IsActive);

            var costCenter = new CostCenter(id, command.Code, command.Title, command.IsActive);

            await nodesRepository.AddAsync(node, cancellationToken);
            await costCentersRepository.AddAsync(costCenter, cancellationToken);

            return id;
        }
    }
}
