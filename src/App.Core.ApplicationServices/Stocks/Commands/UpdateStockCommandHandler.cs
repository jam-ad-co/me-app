using App.Core.Domain.Stocks.Contracts;
using App.Core.Domain.Stocks.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Stocks.Commands
{
    public class UpdateStockCommandHandler : CommandHandler<UpdateStockCommand>
    {
        private readonly IStocksRepository stocksRepository;

        public UpdateStockCommandHandler(IStocksRepository stocksRepository)
        {
            this.stocksRepository = stocksRepository;
        }

        public override async Task HandleAsync(UpdateStockCommand command, CancellationToken cancellationToken = default)
        {
            var stock = await stocksRepository.GetAsync(command.Id, cancellationToken);

            stock.IfNull().Throw<NotFoundException>();

            stock.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            var codeIsDuplicate = await stocksRepository.CodeExistsAsync(stock.Id, command.Code, cancellationToken);
            codeIsDuplicate.IfTrue().Throw<StockCodeConflictException>();

            var titleIsDuplicate = await stocksRepository.TitleExistsAsync(stock.Id, command.Title, cancellationToken);
            titleIsDuplicate.IfTrue().Throw<StockTitleConflictException>();

            stock.Update(command.Code, command.Title);
        }
    }
}
