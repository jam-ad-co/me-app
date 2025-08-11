using App.Core.Domain.Common.CashDesks;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.CashDesks.Commands
{
    public class DeleteCashDeskCommand : ICommand
    {
        public DeleteCashDeskCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }

    public class DeleteCashDeskCommandHandler : ApplicationCommandHandler<DeleteCashDeskCommand>
    {
        private readonly ICashDesksRepository cashDesksRepository;

        public DeleteCashDeskCommandHandler(ICashDesksRepository cashDesksRepository)
        {
            this.cashDesksRepository = cashDesksRepository;
        }

        public override async Task HandleAsync(DeleteCashDeskCommand command, CancellationToken cancellationToken = default)
        {
            var cashDesk = await cashDesksRepository.GetAsync(command.Id, cancellationToken);
            cashDesk.IfNull().Throw<NotFoundException>();

            cashDesk.Delete();

            await cashDesksRepository.RemoveAsync(cashDesk, cancellationToken);
        }
    }
}
