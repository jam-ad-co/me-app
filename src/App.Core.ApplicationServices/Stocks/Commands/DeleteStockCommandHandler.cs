using App.Core.Domain.Stocks.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Stocks.Commands
{
    public class DeleteStockCommandHandler : CommandHandler<DeleteStockCommand>
    {
        private readonly IStocksRepository stocksRepository;

        public DeleteStockCommandHandler(IStocksRepository stocksRepository)
        {
            this.stocksRepository = stocksRepository;
        }

        public override async Task HandleAsync(DeleteStockCommand command, CancellationToken cancellationToken = default)
        {
            var stock = await stocksRepository.GetAsync(command.Id, cancellationToken);

            stock.IfNull().Throw<NotFoundException>();

            stock.Delete();

            await stocksRepository.RemoveAsync(stock, cancellationToken);
        }
    }

}
