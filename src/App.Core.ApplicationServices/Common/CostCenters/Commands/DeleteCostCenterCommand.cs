using App.Core.ApplicationsServices;
using App.Core.Domain.Common.CostCenters;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.CostCenters.Commands
{
    public class DeleteCostCenterCommand : ICommand
    {
        public DeleteCostCenterCommand(short id)
        {
            Id = id;
        }

        public short Id { get; set; }
    }

    public class DeleteCostCenterCommandHandler : ApplicationCommandHandler<DeleteCostCenterCommand>
    {
        private readonly ICostCentersRepository costCentersRepository;

        public DeleteCostCenterCommandHandler(ICostCentersRepository costCentersRepository)
        {
            this.costCentersRepository = costCentersRepository;
        }

        public override async Task HandleAsync(DeleteCostCenterCommand command, CancellationToken cancellationToken = default)
        {
            var costCenter = await costCentersRepository.GetAsync(command.Id, cancellationToken);
            costCenter.IfNull().Throw<NotFoundException>();

            costCenter.Delete();

            await costCentersRepository.RemoveAsync(costCenter, cancellationToken);
        }
    }
}
