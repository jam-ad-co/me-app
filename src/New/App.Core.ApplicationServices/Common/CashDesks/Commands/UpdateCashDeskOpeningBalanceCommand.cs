using App.Core.Domain.Common.CashDesks;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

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
        private readonly ICashDesksRepository cashDesksRepository;

        public UpdateCashDeskOpeningBalanceCommandHandler(ICashDesksRepository cashDesksRepository)
        {
            this.cashDesksRepository = cashDesksRepository;
        }

        public override async Task HandleAsync(UpdateCashDeskOpeningBalanceCommand command, CancellationToken cancellationToken = default)
        {
            var cashDesk = await cashDesksRepository.GetByIdAsync(command.Id, cancellationToken);

            cashDesk.IfNull().Throw<NotFoundException>();

            cashDesk.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            cashDesk.UpdateOpeningBalance(FiscalPeriodId, command.OpeningBalance);

            await cashDesksRepository.UpdateAsync(cashDesk, cancellationToken);
        }
    }
}
