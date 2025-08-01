using App.Core.Domain.Common.Stocks;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Stocks.Commands
{
    public class DeleteStockCommand : ICommand
    {
        public DeleteStockCommand(short id)
        {
            Id = id;
        }

        public short Id { get; set; }
    }

    public class DeleteStockCommandHandler : ApplicationCommandHandler<DeleteStockCommand>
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

            await stocksRepository.RemoveAsync(stock);
        }
    }
}
