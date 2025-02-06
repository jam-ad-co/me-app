using App.Core.ApplicationServices.Stocks.DTOs;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Stocks.Queries
{
    public class GetAllStocksQuery : IQuery<IEnumerable<StockDto>>
    {
    }

}
