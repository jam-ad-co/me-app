using App.Core.Domain.Common.CostCenters;
using App.Core.Domain.Common.Nodes;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.CostCenters.Commands
{
    public class DeleteCostCenterCommand : ICommand
    {
        public DeleteCostCenterCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteCostCenterCommandHandler : ApplicationCommandHandler<DeleteCostCenterCommand>
    {
        private readonly ICostCentersRepository costCentersRepository;
        private readonly INodesRepository nodesRepository;

        public DeleteCostCenterCommandHandler(ICostCentersRepository bankAccountsRepository,
            INodesRepository nodesRepository)
        {
            this.costCentersRepository = bankAccountsRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task HandleAsync(DeleteCostCenterCommand command, CancellationToken cancellationToken = default)
        {
            var node = await nodesRepository.GetAsync(command.Id, cancellationToken);
            var costCenter = await costCentersRepository.GetAsync(command.Id, cancellationToken);

            (node is null || costCenter is null).IfTrue().Throw<NotFoundException>();

            costCenter.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            costCenter.Delete();
            node.Delete();

            await costCentersRepository.RemoveAsync(costCenter, cancellationToken);
            await nodesRepository.RemoveAsync(node, cancellationToken);
        }
    }
}
