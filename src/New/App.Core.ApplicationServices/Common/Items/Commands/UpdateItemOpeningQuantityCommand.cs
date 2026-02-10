using App.Core.Domain.Common.Items;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Domain.Exceptions;

namespace App.Core.ApplicationServices.Common.Items.Commands
{
    public class UpdateItemOpeningQuantityCommand : ICommand 
    {
        public UpdateItemOpeningQuantityCommand(int itemId, short warehouseId, decimal quantity, decimal purchasePrice)
        {
            ItemId = itemId;
            WarehouseId = warehouseId;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
        }

        public int ItemId { get; set; }
        public short WarehouseId { get; set; }
        public decimal Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
    }

    public class UpdateItemOpeningQuantityCommandHandler : ApplicationCommandHandler<UpdateItemOpeningQuantityCommand>
    {
        private readonly IItemsRepository itemsRepository;

        public UpdateItemOpeningQuantityCommandHandler(IItemsRepository itemsRepository)
        {
            this.itemsRepository = itemsRepository;
        }

        public override async Task HandleAsync(UpdateItemOpeningQuantityCommand command, CancellationToken cancellationToken = default)
        {
            var item = await itemsRepository.GetByIdAsync(command.ItemId, cancellationToken);

            item.IfNull().Throw<NotFoundException>();

            if (item.Type == ItemType.Service)
                throw BusinessException.Create("امکان ثبت موجودی اولیه برای سرویس ها وجود ندارد.");

            // TODD: check fiscalperiod. just in first period is posible to define opening

            item.AddOrUpdateOpeningBalance(FiscalPeriodId, command.WarehouseId, command.Quantity, command.PurchasePrice);

            await itemsRepository.UpdateAsync(item, cancellationToken);
        }
    }
}
