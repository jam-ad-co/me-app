using App.Core.Domain.Common.CashBoxes;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.CashBoxes.Commands
{
    public class DeleteCashBoxCommand : ICommand
    {
        public DeleteCashBoxCommand(short id)
        {
            Id = id;
        }

        public short Id { get; set; }
    }

    public class DeleteCashBoxCommandHandler : CommandHandler<DeleteCashBoxCommand>
    {
        private readonly ICashBoxesRepository cashBoxesRepository;

        public DeleteCashBoxCommandHandler(ICashBoxesRepository cashBoxesRepository)
        {
            this.cashBoxesRepository = cashBoxesRepository;
        }

        public override async Task HandleAsync(DeleteCashBoxCommand command, CancellationToken cancellationToken = default)
        {
            var cashBox = await cashBoxesRepository.GetAsync(command.Id, cancellationToken);
            cashBox.IfNull().Throw<NotFoundException>();

            cashBox.Delete();

            await cashBoxesRepository.RemoveAsync(cashBox, cancellationToken);
        }
    }
}
