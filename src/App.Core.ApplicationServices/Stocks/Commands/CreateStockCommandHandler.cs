using App.Core.Domain.Stocks.Contracts;
using App.Core.Domain.Stocks.Entites;
using App.Core.Domain.Stocks.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Stocks.Commands
{
    public class CreateStockCommandHandler : CommandHandler<CreateStockCommand, long>
    {
        private readonly IStocksRepository stocksRepository;

        public CreateStockCommandHandler(IStocksRepository stocksRepository)
        {
            this.stocksRepository = stocksRepository;
        }

        public override async Task<long> HandleAsync(CreateStockCommand command, CancellationToken cancellationToken = default)
        {
            var codeIsDuplicate = await stocksRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeIsDuplicate.IfTrue().Throw<StockCodeConflictException>();

            var titleIsDuplicate = await stocksRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleIsDuplicate.IfTrue().Throw<StockTitleConflictException>();

            var id = await stocksRepository.GenerateNextIdAsync(cancellationToken);
            var stock = new Stock(id, command.Code, command.Title);

            await stocksRepository.AddAsync(stock, cancellationToken);

            return id;
        }
    }
}
