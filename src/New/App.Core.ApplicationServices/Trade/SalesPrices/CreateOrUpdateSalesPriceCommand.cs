using App.Core.Domain.Trade.SalesPrices;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Trade.SalesPrices
{
    public class CreateOrUpdateSalesPricesCommand : ICommand
    {
        public List<Line> Lines { get; set; } = [];

        public record Line(int ItemId, short SaleTypeId, short UnitId, decimal Price, decimal Discount);
    }

    public class CreateOrUpdateSalesPriceCommandHandler : ApplicationCommandHandler<CreateOrUpdateSalesPricesCommand>
    {
        private readonly ISalesPricesRepository salesPricesRepository;

        public CreateOrUpdateSalesPriceCommandHandler(ISalesPricesRepository salesPricesRepository)
        {
            this.salesPricesRepository = salesPricesRepository;
        }

        public override async Task HandleAsync(CreateOrUpdateSalesPricesCommand command, CancellationToken cancellationToken = default)
        {
            var addedItems = new List<SalesPrice>();
            var updatedItems = new List<SalesPrice>();  

            foreach (var line in command.Lines)
            {
                var salesPrice = await salesPricesRepository.GetAsync(line.ItemId, line.SaleTypeId, line.UnitId, cancellationToken);

                if (salesPrice is null)
                {
                    var id = await salesPricesRepository.GenerateNextIdAsync(cancellationToken);
                    salesPrice = new SalesPrice(id, line.ItemId, line.SaleTypeId, line.UnitId, line.Price, line.Discount);

                    addedItems.Add(salesPrice);
                }
                else 
                {
                    salesPrice.Update(line.Price, line.Discount);
                    updatedItems.Add(salesPrice);
                }
            }

            await salesPricesRepository.AddAsync(addedItems, cancellationToken);
            await salesPricesRepository.UpdateAsync(updatedItems, cancellationToken);
        }
    }
}
