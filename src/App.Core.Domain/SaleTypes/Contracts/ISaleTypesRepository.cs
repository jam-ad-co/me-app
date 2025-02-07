using App.Core.Domain.SaleTypes.Entities;

namespace App.Core.Domain.SaleTypes.Contracts
{
    public interface ISaleTypesRepository : IRepository<SaleType, long>
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(long currentId, string newTitle, CancellationToken cancellationToken = default);
    }
}
