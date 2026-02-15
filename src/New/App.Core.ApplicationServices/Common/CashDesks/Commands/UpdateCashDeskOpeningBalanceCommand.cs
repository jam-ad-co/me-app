using App.Core.Domain.Common.CashDesks;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.CashDesks.Commands
{
    public class UpdateCashDeskOpeningBalanceCommand : ICommand
    {
        public UpdateCashDeskOpeningBalanceCommand(int id, decimal openingBalance, int? version)
        {
            Id = id;
            OpeningBalance = openingBalance;
            Version = version;
        }

        public int Id { get; set; }
        public decimal OpeningBalance { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateCashDeskOpeningBalanceCommandHandler : ApplicationCommandHandler<UpdateCashDeskOpeningBalanceCommand>
    {
        private readonly ICashDeskRepository cashDesksRepository;

        public UpdateCashDeskOpeningBalanceCommandHandler(ICashDeskRepository cashDesksRepository)
        {
            this.cashDesksRepository = cashDesksRepository;
        }

        public override async Task HandleAsync(UpdateCashDeskOpeningBalanceCommand command, CancellationToken cancellationToken = default)
        {
            var cashDesk = await cashDesksRepository.FindOrThrowAsync(command.Id, cancellationToken);
            
            cashDesk.EnsureVersionUnchanged(command.Version);

            cashDesk.UpdateOpeningBalance(FiscalPeriodId, command.OpeningBalance);
        }
    }
}
