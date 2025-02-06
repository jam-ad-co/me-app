using App.Core.Domain.Stocks.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Stocks.Commands
{
    public class SetDefaultStockCommandHandler : CommandHandler<SetDefaultStockCommand>
    {
        private readonly IStocksRepository stocksRepository;

        public SetDefaultStockCommandHandler(IStocksRepository stocksRepository)
        {
            this.stocksRepository = stocksRepository;
        }

        public override async Task HandleAsync(SetDefaultStockCommand command, CancellationToken cancellationToken = default)
        {
            var stock = await stocksRepository.GetAsync(command.Id, cancellationToken);

            stock.IfNull().Throw<NotFoundException>();

            var currentDefaultStock = await stocksRepository.GetDefaultAsync(cancellationToken);

            if (currentDefaultStock is not null 
                && currentDefaultStock.Id != command.Id) 
                currentDefaultStock.UnsetDefault();

            stock.SetDefault();
        }
    }
}
