using App.Core.Domain.Common.CostCenters;
using App.Core.Domain.Common.Nodes;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.CostCenters.Commands
{
    public class UpdateCostCenterCommand : ICommand
    {
        public UpdateCostCenterCommand(int id, string code, string title, bool isActive, int? version)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;
            Version = version;
        }

        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateCostCenterCommandHandler : ApplicationCommandHandler<UpdateCostCenterCommand>
    {
        private readonly ICostCentersRepository costCentersRepository;
        private readonly INodesRepository nodesRepository;

        public UpdateCostCenterCommandHandler(ICostCentersRepository costCentersRepository,
            INodesRepository nodesRepository)
        {
            this.costCentersRepository = costCentersRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task HandleAsync(UpdateCostCenterCommand command, CancellationToken cancellationToken = default)
        {
            var node = await nodesRepository.GetAsync(command.Id, cancellationToken);
            var costCenter = await costCentersRepository.GetAsync(command.Id, cancellationToken);

            (node is null || costCenter is null).IfTrue().Throw<NotFoundException>();

            costCenter.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = costCenter.Code;

            if (command.Code != costCenter.Code)
            {
                var codeExists = await costCentersRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeExists.IfTrue().Throw(CostCenterExceptions.CodeConflictException());
            }

            if (command.Title != costCenter.Title)
            {
                var titleExists = await costCentersRepository.TitleExistsAsync(command.Title, cancellationToken);
                titleExists.IfTrue().Throw(CostCenterExceptions.TitleConflictException());
            }

            node.Update(command.Code, command.Title, command.IsActive);
            costCenter.Update(command.Code, command.Title, command.IsActive);

            await nodesRepository.UpdateAsync(node, cancellationToken);
            await costCentersRepository.UpdateAsync(costCenter, cancellationToken);
        }
    }
}
