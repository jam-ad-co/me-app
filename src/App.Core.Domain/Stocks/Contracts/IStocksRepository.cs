using App.Core.Domain.Stocks.Entites;

namespace App.Core.Domain.Stocks.Contracts
{
    public interface IStocksRepository : IRepository<Stock, long>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken);
        Task<bool> CodeExistsAsync(long currentId, string newCode, CancellationToken cancellationToken);
        Task<Stock> GetDefaultAsync(CancellationToken cancellationToken);
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(long currentId, string newTitle, CancellationToken cancellationToken = default);
    }
}
