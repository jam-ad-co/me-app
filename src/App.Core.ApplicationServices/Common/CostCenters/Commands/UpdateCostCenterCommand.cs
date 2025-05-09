using App.Core.ApplicationsServices;
using App.Core.Domain.Common.CashBoxes;
using App.Core.Domain.Common.CostCenters;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.CostCenters.Commands
{
    public class UpdateCostCenterCommand : ICommand
    {
        public UpdateCostCenterCommand(short id, string code, string title, bool isActive, int version)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;
            Version = version;
        }

        public short Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public int Version { get; set; }
    }

    public class UpdateCostCenterCommandHandler : ApplicationCommandHandler<UpdateCostCenterCommand>
    {
        private readonly ICostCentersRepository costCentersRepository;

        public UpdateCostCenterCommandHandler(ICostCentersRepository costCentersRepository)
        {
            this.costCentersRepository = costCentersRepository;
        }

        public override async Task HandleAsync(UpdateCostCenterCommand command, CancellationToken cancellationToken = default)
        {
            var costCenter = await costCentersRepository.GetAsync(command.Id, cancellationToken);
            costCenter.IfNull().Throw<NotFoundException>();

            costCenter.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (command.Code != costCenter.Code)
            {
                var codeIsDuplicate = await costCentersRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeIsDuplicate.IfTrue().Throw(CostCenterExceptions.CostCenterCodeConflictException);
            }

            if (command.Title != costCenter.Title) 
            {
                var titleIsDuplicate = await costCentersRepository.TitleExistsAsync(command.Title, cancellationToken);
                titleIsDuplicate.IfTrue().Throw(CostCenterExceptions.CostCenterTitleConflictException);
            }

            costCenter.Update(command.Code, command.Title, command.IsActive);
        }
    }
}
