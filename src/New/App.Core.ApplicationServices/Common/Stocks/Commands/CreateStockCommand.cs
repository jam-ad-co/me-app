using App.Core.Domain.Common.Stocks;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Stocks.Commands
{
    public class CreateStockCommand : ICommand<short>
    {
        public CreateStockCommand(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;
            IsActive = isActive;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateStockCommandHandler : ApplicationCommandHandler<CreateStockCommand, short>
    {
        private readonly IStocksRepository stocksRepository;

        public CreateStockCommandHandler(IStocksRepository stocksRepository)
        {
            this.stocksRepository = stocksRepository;
        }

        public override async Task<short> HandleAsync(CreateStockCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await stocksRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(StockExceptions.StockCodeConflictException());

            var titleExists = await stocksRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleExists.IfTrue().Throw(StockExceptions.StockTitleConflictException());

            var id = await stocksRepository.GenerateNextIdAsync(cancellationToken);
            var stock = new Stock(id, command.Code, command.Title, command.IsActive);

            await stocksRepository.AddAsync(stock, cancellationToken);

            return id;
        }
    }
}
