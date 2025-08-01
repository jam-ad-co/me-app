using App.Core.Domain.Common.Stocks;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Stocks.Commands
{
    public class UpdateStockCommand : ICommand
    {
        public UpdateStockCommand(short id, string code, string title, bool isActive, int version)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;
            Version = version;
        }

        public short Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public int Version { get; set; }
    }

    public class UpdateStockCommandHandler : ApplicationCommandHandler<UpdateStockCommand>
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

            if (command.Code != stock.Code)
            {
                var codeExists = await stocksRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeExists.IfTrue().Throw(StockExceptions.StockCodeConflictException());
            }

            if (command.Title != stock.Title)
            {
                var titleExists = await stocksRepository.TitleExistsAsync(command.Title, cancellationToken);
                titleExists.IfTrue().Throw(StockExceptions.StockTitleConflictException());
            }

            stock.Update(command.Code, command.Title, command.IsActive);
        }
    }
}
