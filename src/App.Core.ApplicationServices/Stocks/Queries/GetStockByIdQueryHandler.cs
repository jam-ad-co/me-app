using App.Core.ApplicationServices.Stocks.DTOs;
using App.Core.Domain.Stocks.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Stocks.Queries
{
    public class GetStockByIdQueryHandler : QueryHandler<GetStockByIdQuery, StockDto>
    {
        private readonly IStocksRepository stocksRepository;

        public GetStockByIdQueryHandler(IStocksRepository stocksRepository)
        {
            this.stocksRepository = stocksRepository;
        }

        public override async Task<StockDto> HandleAsync(GetStockByIdQuery query, CancellationToken cancellationToken = default)
        {
            var stock = await stocksRepository.GetAll()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == query.Id, cancellationToken);

            stock.IfNull().Throw<NotFoundException>();

            var result = StockDto.FromStock(stock);

            return result;
        }
    }

}
