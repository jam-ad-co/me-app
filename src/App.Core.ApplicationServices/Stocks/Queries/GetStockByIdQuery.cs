using App.Core.ApplicationServices.Stocks.DTOs;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Stocks.Queries
{
    public class GetStockByIdQuery : IQuery<StockDto>
    {
        public GetStockByIdQuery(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

}
