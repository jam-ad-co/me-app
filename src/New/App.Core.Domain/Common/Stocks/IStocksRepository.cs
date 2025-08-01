using App.Shared.Domain;

namespace App.Core.Domain.Common.Stocks
{
    public interface IStocksRepository : IRepository<Stock, short>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
