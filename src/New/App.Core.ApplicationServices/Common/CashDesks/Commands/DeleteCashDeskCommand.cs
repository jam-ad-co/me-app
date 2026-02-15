using App.Core.Domain.Common.CashDesks;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.CashDesks.Commands
{
    public class DeleteCashDeskCommand : ICommand
    {
        public DeleteCashDeskCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteCashDeskCommandHandler : ApplicationCommandHandler<DeleteCashDeskCommand>
    {
        private readonly ICashDeskRepository cashDeskRepository;

        public DeleteCashDeskCommandHandler(ICashDeskRepository cashDeskRepository)
        {
            this.cashDeskRepository = cashDeskRepository;
        }

        public override async Task HandleAsync(DeleteCashDeskCommand command, CancellationToken cancellationToken = default)
        {
            var cashDesk = await cashDeskRepository.FindOrThrowAsync(command.Id, cancellationToken);
            
            cashDesk.EnsureVersionUnchanged(command.Version);

            cashDesk.Delete();

            await cashDeskRepository.RemoveAsync(cashDesk, cancellationToken);
        }
    }
}
