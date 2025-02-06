using App.Core.ApplicationServices.Stocks.DTOs;
using App.Core.Domain.Stocks.Contracts;
using App.Framework.ApplicationServices;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Stocks.Queries
{
    public class GetAllStocksQueryHandler : QueryHandler<GetAllStocksQuery, IEnumerable<StockDto>>
    {
        private readonly IStocksRepository stocksRepository;

        public GetAllStocksQueryHandler(IStocksRepository stocksRepository)
        {
            this.stocksRepository = stocksRepository;
        }

        public override async Task<IEnumerable<StockDto>> HandleAsync(GetAllStocksQuery query, CancellationToken cancellationToken = default)
        {
            var result = await stocksRepository.GetAll()
                .AsNoTracking()
                .OrderBy(x => x.Title)
                .Select(x => StockDto.FromStock(x))
                .ToListAsync();

            return result;
        }
    }

}
