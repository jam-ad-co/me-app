using App.Core.Domain.Inventory.WarehouseReceipts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Inventory.WarehouseReceipts.Commands
{
    public class DeleteWarehouseReceiptCommand : ICommand
    {
        public DeleteWarehouseReceiptCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteWarehouseReceiptCommandHandler : ApplicationCommandHandler<DeleteWarehouseReceiptCommand>
    {
        private readonly IWarehouseReceiptRepository warehouseReceiptRepository;

        public DeleteWarehouseReceiptCommandHandler(IWarehouseReceiptRepository warehouseReceiptRepository)
        {
            this.warehouseReceiptRepository = warehouseReceiptRepository;
        }

        public override async Task HandleAsync(DeleteWarehouseReceiptCommand command, CancellationToken cancellationToken = default)
        {
            var warehouseReceipt = await warehouseReceiptRepository.FindByIdAsync(command.Id, cancellationToken);
            if (warehouseReceipt == null)
                throw new NotFoundException();

            warehouseReceipt.EnsureVersionUnchanged(command.Version);

            if (await warehouseReceiptRepository.HasStocktakingConflictAsync(warehouseReceipt.IssueDate, warehouseReceipt.WarehouseId, cancellationToken))
                throw WarehouseReceiptExceptions.StocktakingConflictException();

            warehouseReceipt.Delete();

            await warehouseReceiptRepository.RemoveAsync(warehouseReceipt, cancellationToken);
        }
    }
}
