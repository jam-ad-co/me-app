using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.CostCenters;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.CostCenters.Commands
{
    public class CreateCostCenterCommand : ICommand<short>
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

    public class CreateCostCenterCommandHandler : ApplicationCommandHandler<CreateCostCenterCommand, short>
    {
        private readonly ICostCentersRepository costCentersRepository;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public CreateCostCenterCommandHandler(ICostCentersRepository costCentersRepository,
            IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.costCentersRepository = costCentersRepository;
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public override async Task<short> HandleAsync(CreateCostCenterCommand command, CancellationToken cancellationToken = default)
        {
            var codeIsDuplicate = await costCentersRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeIsDuplicate.IfTrue().Throw(CostCenterExceptions.CostCenterCodeConflictException);

            var titleIsDuplicate = await costCentersRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(CostCenterExceptions.CostCenterTitleConflictException);

            var id = await costCentersRepository.GenerateNextIdAsync(cancellationToken);
            var detailedAccountId = await detailedAccountsRepository.GenerateNextIdAsync(cancellationToken);
            id = (short)detailedAccountId;
            var costCenter = new CostCenter(id, command.Code, command.Title, command.IsActive, detailedAccountId);

            await costCentersRepository.AddAsync(costCenter, cancellationToken);

            return id;
        }
    }
}
