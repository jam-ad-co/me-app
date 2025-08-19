using App.Core.Domain.Trade.SalesPrices;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Trade.SalesPrices
{
    public class DeleteSalesPricesCommand : ICommand
    {
        public List<Line> Lines { get; set; }

        public record Line(int ItemId, short SaleTypeId, short UnitId);
    }

    public class DeleteSalesPricesCommandHandler : ApplicationCommandHandler<DeleteSalesPricesCommand>
    {
        private readonly ISalesPricesRepository salesPricesRepository;

        public DeleteSalesPricesCommandHandler(ISalesPricesRepository salesPricesRepository)
        {
            this.salesPricesRepository = salesPricesRepository;
        }

        public override async Task HandleAsync(DeleteSalesPricesCommand command, CancellationToken cancellationToken = default)
        {
            var deletedItems = new List<SalesPrice>();

            foreach (var line in command.Lines)
            {
                var salesPrice = await salesPricesRepository.GetAsync(line.ItemId, line.SaleTypeId, line.UnitId, cancellationToken);
                salesPrice.Delete();
            }

            await salesPricesRepository.RemoveAsync(deletedItems, cancellationToken);
        }
    }
}
