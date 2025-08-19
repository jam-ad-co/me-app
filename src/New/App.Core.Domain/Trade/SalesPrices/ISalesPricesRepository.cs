using App.Shared.Domain;

namespace App.Core.Domain.Trade.SalesPrices
{
    public interface ISalesPricesRepository : IRepository<SalesPrice, long>
    {
        Task<SalesPrice> GetAsync(int itemId, short saleTypeId, short unitId, CancellationToken cancellationToken = default);
    }
}
