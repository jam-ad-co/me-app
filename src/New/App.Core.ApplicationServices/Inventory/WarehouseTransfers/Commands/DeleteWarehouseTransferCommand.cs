using App.Core.Domain.Inventory.WarehouseTransfers;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Inventory.WarehouseTransfers.Commands
{
    public class DeleteWarehouseTransferCommand : ICommand
    {
        public DeleteWarehouseTransferCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteWarehouseTransferCommandHandler : ApplicationCommandHandler<DeleteWarehouseTransferCommand>
    {
        private readonly IWarehouseTransferRepository warehouseTransferRepository;

        public DeleteWarehouseTransferCommandHandler(IWarehouseTransferRepository warehouseTransferRepository)
        {
            this.warehouseTransferRepository = warehouseTransferRepository;
        }

        public override async Task HandleAsync(DeleteWarehouseTransferCommand command, CancellationToken cancellationToken = default)
        {
            var warehouseTransfer = await warehouseTransferRepository.FindByIdAsync(command.Id, cancellationToken);
            if (warehouseTransfer == null)
                throw new NotFoundException();

            warehouseTransfer.EnsureVersionUnchanged(command.Version);

            //TODO: check StocktakingConflict

            warehouseTransfer.Delete();

            await warehouseTransferRepository.RemoveAsync(warehouseTransfer, cancellationToken);
        }
    }
}
